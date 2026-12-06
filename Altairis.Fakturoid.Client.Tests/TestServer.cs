using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// A request as the <see cref="TestServer"/> received it.
/// </summary>
internal sealed class TestRequest {
    internal TestRequest(string method, string target, Dictionary<string, string> headers, string body, int connection) {
        this.Method = method;
        this.Target = target;
        this.Headers = headers;
        this.Body = body;
        this.Connection = connection;
    }

    internal string Method { get; }

    /// <summary>
    /// The path with its query; host and port for CONNECT.
    /// </summary>
    internal string Target { get; }

    internal string Path => this.Target.Split('?')[0];

    internal IReadOnlyDictionary<string, string> Headers { get; }

    internal string Body { get; }

    /// <summary>
    /// The number of the TCP connection it came on, counted from 1 in the order of acceptance.
    /// </summary>
    internal int Connection { get; }

    internal bool IsToken => this.Path.EndsWith("/oauth/token", StringComparison.Ordinal);

    internal string Header(string name) => this.Headers.TryGetValue(name, out var value) ? value : null;
}

/// <summary>
/// The answer of the <see cref="TestServer"/> to one request.
/// </summary>
internal sealed class TestReply {
    internal HttpStatusCode Status { get; set; } = HttpStatusCode.OK;

    internal List<KeyValuePair<string, string>> Headers { get; } = new();

    internal byte[] Body { get; set; } = new byte[0];

    /// <summary>
    /// A generated body of this many bytes instead of <see cref="Body"/>, written in chunks of 64 KB.
    /// </summary>
    internal long? Generated { get; set; }

    /// <summary>
    /// A pause before every chunk of a generated body.
    /// </summary>
    internal int ChunkPause { get; set; }

    /// <summary>
    /// Awaited before the status line is written.
    /// </summary>
    internal Func<Task> BeforeHeaders { get; set; }

    /// <summary>
    /// Awaited before the last chunk of a generated body is written.
    /// </summary>
    internal Func<Task> BeforeLastChunk { get; set; }

    /// <summary>
    /// The status line and the headers, then nothing until the server is disposed.
    /// </summary>
    internal bool StallAfterHeaders { get; set; }

    /// <summary>
    /// Closes the connection without an answer.
    /// </summary>
    internal bool Drop { get; set; }

    internal static TestReply Json(HttpStatusCode status, string json) => new TestReply { Status = status, Body = Encoding.UTF8.GetBytes(json) }.With("Content-Type", "application/json");

    internal TestReply With(string name, string value) {
        this.Headers.Add(new KeyValuePair<string, string>(name, value));
        return this;
    }
}

/// <summary>
/// A small HTTP/1.1 server on 127.0.0.1 with keep-alive. It records every request with the number of its connection, counts accepted
/// and concurrently open connections, and answers like Fakturoid unless <see cref="Script"/> answers. A CONNECT request is recorded and
/// answered with 502, which makes it the recording proxy of <see cref="Guard"/>. No HttpListener: it cannot count TCP connections.
/// </summary>
internal sealed class TestServer : IDisposable {
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource stop = new();
    private readonly object gate = new();
    private readonly List<TestRequest> requests = new();
    private readonly List<string> connects = new();
    private readonly List<TcpClient> clients = new();
    private int accepted, open, maxOpen, tokens;

    internal TestServer() {
        this.listener.Start();
        _ = this.AcceptAsync();
    }

    /// <summary>
    /// Answers a request; null, or a null result, gives the default answer (<see cref="Answer"/>).
    /// </summary>
    internal Func<TestRequest, TestReply> Script { get; set; }

    /// <summary>
    /// The lifetime in seconds of the access tokens the default answer issues.
    /// </summary>
    internal int ExpiresIn { get; set; } = 7200;

    internal Uri Root => new("http://127.0.0.1:" + ((IPEndPoint)this.listener.LocalEndpoint).Port.ToString(CultureInfo.InvariantCulture) + "/");

    internal Uri BaseAddress => new(this.Root, "api/v3/");

    internal int Accepted { get { lock (this.gate) return this.accepted; } }

    internal int MaxOpen { get { lock (this.gate) return this.maxOpen; } }

    internal TestRequest[] Requests { get { lock (this.gate) return this.requests.ToArray(); } }

    internal string[] Connects { get { lock (this.gate) return this.connects.ToArray(); } }

    /// <summary>
    /// The last access token issued: <c>tok-&lt;port&gt;-&lt;n&gt;</c>, so the tokens of two servers differ.
    /// </summary>
    internal string LastToken => this.Token(Volatile.Read(ref this.tokens));

    /// <summary>
    /// A wait that ends only when the server is disposed: <c>BeforeHeaders = server.Stall</c> holds a reply.
    /// </summary>
    internal Task Stall() => Task.Delay(Timeout.Infinite, this.stop.Token);

    /// <summary>
    /// The default answer: tokens, revoke, user.json and account.json as Fakturoid answers them, an empty JSON object for anything else.
    /// </summary>
    internal TestReply Answer(TestRequest request) {
        var path = request.Path;
        if (request.IsToken) {
            var token = this.Token(Interlocked.Increment(ref this.tokens));
            return TestReply.Json(HttpStatusCode.OK, "{\"access_token\":\"" + token + "\",\"token_type\":\"Bearer\",\"expires_in\":" + this.ExpiresIn.ToString(CultureInfo.InvariantCulture) + "}");
        }
        if (path.EndsWith("/oauth/revoke", StringComparison.Ordinal)) return new TestReply();
        if (path.EndsWith("/user.json", StringComparison.Ordinal)) return TestReply.Json(HttpStatusCode.OK, "{\"id\":7,\"full_name\":\"Test User\",\"default_account\":\"acc\",\"accounts\":[{\"slug\":\"acc\",\"name\":\"Test\"}]}");
        if (path.EndsWith("/account.json", StringComparison.Ordinal)) return TestReply.Json(HttpStatusCode.OK, "{\"name\":\"Test Account\"}");
        return TestReply.Json(HttpStatusCode.OK, "{}");
    }

    public void Dispose() {
        if (this.stop.IsCancellationRequested) return;
        this.stop.Cancel();
        this.listener.Stop();
        lock (this.gate) {
            foreach (var client in this.clients) client.Close();
        }
    }

    private string Token(int number) => "tok-" + ((IPEndPoint)this.listener.LocalEndpoint).Port.ToString(CultureInfo.InvariantCulture) + "-" + number.ToString(CultureInfo.InvariantCulture);

    private async Task AcceptAsync() {
        while (true) {
            TcpClient client;
            try {
                client = await this.listener.AcceptTcpClientAsync().ConfigureAwait(false);
            } catch (Exception) {
                return; // stopped
            }
            int number;
            lock (this.gate) {
                number = ++this.accepted;
                this.maxOpen = Math.Max(this.maxOpen, ++this.open);
                this.clients.Add(client);
            }
            _ = this.ServeAsync(client, number);
        }
    }

    private async Task ServeAsync(TcpClient client, int number) {
        var token = this.stop.Token;
        try {
            var stream = client.GetStream();
            var input = new Input(stream, token);
            while (true) {
                int end;
                while ((end = input.HeaderEnd()) < 0) {
                    if (!await input.FillAsync().ConfigureAwait(false)) return;
                }
                var lines = input.Take(end + 4, Encoding.ASCII).Split(new[] { "\r\n" }, StringSplitOptions.None);
                var requestLine = lines[0].Split(' ');
                var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var line in lines.Skip(1).Where(l => l.Length > 0)) {
                    var colon = line.IndexOf(':');
                    var name = line.Substring(0, colon);
                    var value = line.Substring(colon + 1).Trim();
                    headers[name] = headers.TryGetValue(name, out var earlier) ? earlier + ", " + value : value;
                }

                if (requestLine[0] == "CONNECT") {
                    lock (this.gate) this.connects.Add(requestLine[1]);
                    await Write(stream, "HTTP/1.1 502 Bad Gateway\r\nContent-Length: 0\r\nConnection: close\r\n\r\n", token).ConfigureAwait(false);
                    return;
                }

                // .NET Framework sends Expect: 100-continue with POST and PATCH and waits for this before the body.
                if (headers.TryGetValue("Expect", out var expect) && expect.IndexOf("100-continue", StringComparison.OrdinalIgnoreCase) >= 0) {
                    await Write(stream, "HTTP/1.1 100 Continue\r\n\r\n", token).ConfigureAwait(false);
                }
                var length = headers.TryGetValue("Content-Length", out var contentLength) ? int.Parse(contentLength, CultureInfo.InvariantCulture) : 0;
                while (input.Filled < length) {
                    if (!await input.FillAsync().ConfigureAwait(false)) return;
                }
                var request = new TestRequest(requestLine[0], requestLine[1], headers, input.Take(length, Encoding.UTF8), number);
                lock (this.gate) this.requests.Add(request);
                var reply = this.Script?.Invoke(request) ?? this.Answer(request);
                if (!await ReplyAsync(stream, reply, token).ConfigureAwait(false)) return;
            }
        } catch (Exception) {
            // The client went away, or the server stopped.
        } finally {
            client.Close();
            lock (this.gate) this.open--;
        }
    }

    private static async Task<bool> ReplyAsync(Stream stream, TestReply reply, CancellationToken token) {
        if (reply.BeforeHeaders != null) await reply.BeforeHeaders().ConfigureAwait(false);
        if (reply.Drop) return false;
        var length = reply.Generated ?? reply.Body.Length;
        var head = new StringBuilder("HTTP/1.1 " + ((int)reply.Status).ToString(CultureInfo.InvariantCulture) + " Test\r\n");
        foreach (var header in reply.Headers) head.Append(header.Key).Append(": ").Append(header.Value).Append("\r\n");
        head.Append("Content-Length: ").Append(length.ToString(CultureInfo.InvariantCulture)).Append("\r\n\r\n");
        await Write(stream, head.ToString(), token).ConfigureAwait(false);
        if (reply.StallAfterHeaders) await Task.Delay(Timeout.Infinite, token).ConfigureAwait(false);

        if (reply.Generated == null) {
            await stream.WriteAsync(reply.Body, 0, reply.Body.Length, token).ConfigureAwait(false);
        } else {
            var chunk = new byte[64 * 1024];
            for (var i = 0; i < chunk.Length; i++) chunk[i] = (byte)i;
            for (long sent = 0; sent < length;) {
                var count = (int)Math.Min(chunk.Length, length - sent);
                if (sent + count == length && reply.BeforeLastChunk != null) await reply.BeforeLastChunk().ConfigureAwait(false);
                if (reply.ChunkPause > 0) await Task.Delay(reply.ChunkPause, token).ConfigureAwait(false);
                await stream.WriteAsync(chunk, 0, count, token).ConfigureAwait(false);
                sent += count;
            }
        }
        await stream.FlushAsync(token).ConfigureAwait(false);
        return true;
    }

    private static Task Write(Stream stream, string text, CancellationToken token) {
        var bytes = Encoding.ASCII.GetBytes(text);
        return stream.WriteAsync(bytes, 0, bytes.Length, token);
    }

    /// <summary>
    /// The bytes read from one connection and not yet consumed.
    /// </summary>
    private sealed class Input {
        private readonly Stream stream;
        private readonly CancellationToken token;
        private byte[] buffer = new byte[16 * 1024];

        internal Input(Stream stream, CancellationToken token) {
            this.stream = stream;
            this.token = token;
        }

        internal int Filled { get; private set; }

        internal async Task<bool> FillAsync() {
            if (this.Filled == this.buffer.Length) Array.Resize(ref this.buffer, this.buffer.Length * 2);
            var read = await this.stream.ReadAsync(this.buffer, this.Filled, this.buffer.Length - this.Filled, this.token).ConfigureAwait(false);
            this.Filled += read;
            return read > 0;
        }

        internal int HeaderEnd() {
            for (var i = 0; i + 3 < this.Filled; i++) {
                if (this.buffer[i] == '\r' && this.buffer[i + 1] == '\n' && this.buffer[i + 2] == '\r' && this.buffer[i + 3] == '\n') return i;
            }
            return -1;
        }

        // The first count bytes as text; they are consumed.
        internal string Take(int count, Encoding encoding) {
            var text = encoding.GetString(this.buffer, 0, count);
            Buffer.BlockCopy(this.buffer, count, this.buffer, 0, this.Filled - count);
            this.Filled -= count;
            return text;
        }
    }
}
