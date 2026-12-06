using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// A request as the <see cref="FakeHandler"/> received it, copied before the library disposes it; <see cref="Message"/> keeps the object itself.
/// </summary>
internal sealed class FakeRequest {
    internal FakeRequest(HttpRequestMessage message, string body) {
        this.Message = message;
        this.Method = message.Method.Method;
        this.Uri = message.RequestUri;
        this.Version = message.Version;
        this.Authorization = message.Headers.Authorization?.ToString();
        this.UserAgent = message.Headers.TryGetValues("User-Agent", out var agents) ? string.Join(" ", agents) : null;
        this.Accept = message.Headers.Accept.ToString();
        this.ExpectContinue = message.Headers.ExpectContinue;
        this.Body = body;
    }

    internal HttpRequestMessage Message { get; }

    internal string Method { get; }

    internal Uri Uri { get; }

    internal Version Version { get; }

    internal string Authorization { get; }

    internal string UserAgent { get; }

    internal string Accept { get; }

    internal string Body { get; }

    internal bool? ExpectContinue { get; }

    internal bool IsToken => this.Uri.AbsolutePath.EndsWith("/oauth/token", StringComparison.Ordinal);

    /// <summary>
    /// The client ID of a Basic authorization.
    /// </summary>
    internal string ClientId {
        get {
            if (this.Authorization == null || !this.Authorization.StartsWith("Basic ", StringComparison.Ordinal)) return null;
            var pair = Encoding.UTF8.GetString(Convert.FromBase64String(this.Authorization.Substring(6)));
            return pair.Substring(0, pair.IndexOf(':'));
        }
    }
}

/// <summary>
/// A response that records whether it was disposed.
/// </summary>
internal sealed class TrackingResponse : HttpResponseMessage {
    internal TrackingResponse(HttpStatusCode status) : base(status) { }

    internal bool Disposed { get; private set; }

    protected override void Dispose(bool disposing) {
        this.Disposed = true;
        base.Dispose(disposing);
    }
}

/// <summary>
/// A handler that answers like Fakturoid without a socket and records every request. The tokens it issues name the client ID
/// (<c>tok-client-12-3</c>), so a test can see whose token a request carried. <see cref="Script"/> answers first when it returns a response.
/// A request for a host other than <c>fakturoid.invalid</c> or a loopback address fails the test.
/// </summary>
internal sealed class FakeHandler : HttpMessageHandler {
    private static int escaped;
    private readonly List<FakeRequest> requests = new();
    private readonly List<TrackingResponse> responses = new();
    private int tokens;

    /// <summary>
    /// The number of requests that any fake handler refused because of their host.
    /// </summary>
    internal static int Escaped => Volatile.Read(ref escaped);

    internal Func<FakeRequest, CancellationToken, Task<HttpResponseMessage>> Script { get; set; }

    internal int ExpiresIn { get; set; } = 7200;

    /// <summary>
    /// The JSON value (for example <c>"\"r2\""</c> or <c>null</c>) of a refresh_token field that the answers to all token requests carry; null leaves the field out, as Fakturoid's documented answer does.
    /// </summary>
    internal string RefreshTokenField { get; set; }

    /// <summary>
    /// False keeps no record of requests and responses, for the tests that measure memory.
    /// </summary>
    internal bool Keep { get; set; } = true;

    internal bool Disposed { get; private set; }

    internal FakeRequest[] Requests { get { lock (this.requests) return this.requests.ToArray(); } }

    internal TrackingResponse[] Responses { get { lock (this.responses) return this.responses.ToArray(); } }

    internal int TokenRequests => this.Requests.Count(r => r.IsToken);

    internal int ApiRequests => this.Requests.Count(r => !r.IsToken);

    /// <summary>
    /// The kinds of the requests so far, in order: "token api api ...".
    /// </summary>
    internal string Kinds => string.Join(" ", this.Requests.Select(r => r.IsToken ? "token" : "api"));

    internal string LastToken { get; private set; }

    internal static TrackingResponse Json(HttpStatusCode status, string json) => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    internal static TrackingResponse Json(int status, string json = "{}") => Json((HttpStatusCode)status, json);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var host = request.RequestUri.Host;
        if (host != "fakturoid.invalid" && !host.EndsWith(".fakturoid.invalid", StringComparison.Ordinal) && !(IPAddress.TryParse(request.RequestUri.DnsSafeHost, out var address) && IPAddress.IsLoopback(address))) {
            Interlocked.Increment(ref escaped);
            throw new AssertFailedException("A request left the test hosts: " + request.RequestUri);
        }
        var recorded = new FakeRequest(request, request.Content == null ? null : await Wait.ReadString(request.Content).ConfigureAwait(false));
        if (this.Keep) {
            lock (this.requests) this.requests.Add(recorded);
        }
        var response = (this.Script == null ? null : await this.Script(recorded, cancellationToken).ConfigureAwait(false)) ?? this.Answer(recorded);
        if (this.Keep && response is TrackingResponse tracking) {
            lock (this.responses) this.responses.Add(tracking);
        }
        return response;
    }

    protected override void Dispose(bool disposing) {
        this.Disposed = true;
        base.Dispose(disposing);
    }

    private TrackingResponse Answer(FakeRequest request) {
        var path = request.Uri.AbsolutePath;
        if (request.IsToken) {
            var token = "tok-" + request.ClientId + "-" + Interlocked.Increment(ref this.tokens).ToString(CultureInfo.InvariantCulture);
            this.LastToken = token;
            return Json(HttpStatusCode.OK, "{\"access_token\":\"" + token + "\",\"token_type\":\"Bearer\",\"expires_in\":" + this.ExpiresIn.ToString(CultureInfo.InvariantCulture) + (this.RefreshTokenField == null ? "" : ",\"refresh_token\":" + this.RefreshTokenField) + "}");
        }
        if (path.EndsWith("/oauth/revoke", StringComparison.Ordinal)) return Json(HttpStatusCode.OK, "");
        if (path.EndsWith("/user.json", StringComparison.Ordinal)) return Json(HttpStatusCode.OK, "{\"id\":7,\"full_name\":\"Test User\",\"default_account\":\"acc\",\"accounts\":[{\"slug\":\"acc\",\"name\":\"Test\"}]}");
        if (path.EndsWith("/account.json", StringComparison.Ordinal)) return Json(HttpStatusCode.OK, "{\"name\":\"Acc\"}");
        if (path.EndsWith(".pdf", StringComparison.Ordinal) || path.EndsWith("/download", StringComparison.Ordinal)) return new TrackingResponse(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[] { 37, 80, 68, 70 }) };
        var subject = path.LastIndexOf("/subjects/", StringComparison.Ordinal);
        if (subject >= 0) {
            var id = path.Substring(subject + 10).Replace(".json", "");
            return Json(HttpStatusCode.OK, "{\"id\":" + id + ",\"name\":\"Subject " + id + "\"}");
        }
        return Json(HttpStatusCode.OK, "{}");
    }
}

/// <summary>
/// Every IHttpClientFactory pipeline of the tests gets its primary handler here, always a <see cref="FakeHandler"/>.
/// </summary>
internal static class TestServices {
    internal static IHttpClientBuilder WithFake(this IHttpClientBuilder builder, Func<FakeHandler> handler) => builder.ConfigurePrimaryHttpMessageHandler(handler);
}

/// <summary>
/// A delegating handler a host would add; it counts the requests that pass it and can change them.
/// </summary>
internal sealed class MarkerHandler : DelegatingHandler {
    private readonly Action<HttpRequestMessage> change;
    private int hits;

    internal MarkerHandler(Action<HttpRequestMessage> change = null) {
        this.change = change;
    }

    internal int Hits => Volatile.Read(ref this.hits);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        Interlocked.Increment(ref this.hits);
        this.change?.Invoke(request);
        return base.SendAsync(request, cancellationToken);
    }
}

/// <summary>
/// An access-token cache in memory that records its calls and removes an entry only while it holds the given token.
/// Each method can be told to throw <see cref="Failure"/>.
/// </summary>
internal sealed class RecordingCache : IFakturoidAccessTokenCache {
    private readonly List<string> calls = new();
    private readonly List<CancellationToken> tokens = new();

    internal ConcurrentDictionary<string, FakturoidCachedAccessToken> Entries { get; } = new(StringComparer.Ordinal);

    internal bool FailGet { get; set; }

    internal bool FailSet { get; set; }

    internal bool FailRemove { get; set; }

    internal Exception Failure { get; set; } = new IOException("The cache is down.");

    /// <summary>
    /// Returned for a key without an entry: a token seeded before the test knows the key.
    /// </summary>
    internal FakturoidCachedAccessToken Fallback { get; set; }

    /// <summary>
    /// "get", "set" and "remove &lt;token&gt;", in order.
    /// </summary>
    internal string[] Calls { get { lock (this.calls) return this.calls.ToArray(); } }

    internal int Gets => this.Calls.Count(c => c == "get");

    internal int Sets => this.Calls.Count(c => c == "set");

    internal int Removes => this.Calls.Count(c => c.StartsWith("remove", StringComparison.Ordinal));

    /// <summary>
    /// The cancellation tokens the library passed.
    /// </summary>
    internal CancellationToken[] Tokens { get { lock (this.calls) return this.tokens.ToArray(); } }

    public Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default) {
        this.Record("get", cancellationToken);
        if (this.FailGet) throw this.Failure;
        return Task.FromResult(this.Entries.TryGetValue(key, out var token) ? token : this.Fallback);
    }

    public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default) {
        this.Record("set", cancellationToken);
        if (this.FailSet) throw this.Failure;
        this.Entries[key] = token;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default) {
        this.Record("remove " + accessToken, cancellationToken);
        if (this.FailRemove) throw this.Failure;
        if (this.Entries.TryGetValue(key, out var token) && token.AccessToken == accessToken) {
            ((ICollection<KeyValuePair<string, FakturoidCachedAccessToken>>)this.Entries).Remove(new KeyValuePair<string, FakturoidCachedAccessToken>(key, token));
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Forgets the calls recorded so far.
    /// </summary>
    internal void ClearCalls() {
        lock (this.calls) {
            this.calls.Clear();
            this.tokens.Clear();
        }
    }

    private void Record(string call, CancellationToken cancellationToken) {
        lock (this.calls) {
            this.calls.Add(call);
            this.tokens.Add(cancellationToken);
        }
    }
}

/// <summary>
/// A clock the tests move by hand.
/// </summary>
internal sealed class FakeClock {
    private long ticks = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero).UtcTicks;

    internal DateTimeOffset Now => new(Interlocked.Read(ref this.ticks), TimeSpan.Zero);

    internal void Advance(TimeSpan by) => Interlocked.Add(ref this.ticks, by.Ticks);
}

/// <summary>
/// One event of the library's event source, copied when it was written.
/// </summary>
internal sealed class RecordedEvent {
    internal RecordedEvent(EventWrittenEventArgs e) {
        this.Id = e.EventId;
        this.Name = e.EventName;
        this.Level = e.Level;
        this.Payload = e.Payload?.ToArray() ?? new object[0];
    }

    internal int Id { get; }

    internal string Name { get; }

    internal EventLevel Level { get; }

    internal object[] Payload { get; }

    public override string ToString() => this.Name + "(" + string.Join(", ", this.Payload) + ")";
}

/// <summary>
/// Listens to the event source <c>Graspea-Fakturoid-Client</c> at the most verbose level.
/// </summary>
internal sealed class EventCollector : EventListener {
    private readonly ConcurrentQueue<RecordedEvent> events = new();

    internal RecordedEvent[] Events => this.events.ToArray();

    internal RecordedEvent[] Take() {
        var taken = new List<RecordedEvent>();
        while (this.events.TryDequeue(out var e)) taken.Add(e);
        return taken.ToArray();
    }

    protected override void OnEventSourceCreated(EventSource eventSource) {
        if (eventSource.Name == "Graspea-Fakturoid-Client") this.EnableEvents(eventSource, EventLevel.Verbose);
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData) {
        if (eventData.EventSource.Name == "Graspea-Fakturoid-Client") this.events.Enqueue(new RecordedEvent(eventData));
    }
}

/// <summary>
/// A write-only stream that counts what it gets; it can run an action on its first write and every time another block of bytes arrived.
/// </summary>
internal sealed class CountingStream : Stream {
    private readonly long every;
    private readonly Action<long> sample;
    private long next;

    internal CountingStream(long every = long.MaxValue, Action<long> sample = null) {
        this.every = every;
        this.sample = sample;
        this.next = every;
    }

    internal long Count { get; private set; }

    internal TaskCompletionSource<bool> FirstWrite { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public override bool CanRead => false;

    public override bool CanSeek => false;

    public override bool CanWrite => true;

    public override long Length => this.Count;

    public override long Position { get => this.Count; set => throw new NotSupportedException(); }

    public override void Write(byte[] buffer, int offset, int count) {
        this.Count += count;
        this.FirstWrite.TrySetResult(true);
        if (this.Count >= this.next) {
            this.next += this.every;
            this.sample?.Invoke(this.Count);
        }
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
        this.Write(buffer, offset, count);
        return Task.CompletedTask;
    }

    public override void Flush() { }

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();
}

/// <summary>
/// A body that gives some bytes and then reads that never complete and ignore their token, as a read on .NET Framework does once it has started.
/// With a count of reads it gives one byte per read instead, and then ends.
/// </summary>
internal sealed class StallStream : Stream {
    private readonly int first;
    private readonly int reads;
    private int done;

    internal StallStream(int first, int reads = 0) {
        this.first = first;
        this.reads = reads;
    }

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
        if (this.reads > 0) {
            if (this.done == this.reads) return Task.FromResult(0);
            this.done++;
            buffer[offset] = 1;
            return Task.FromResult(1);
        }
        if (this.done > 0) return new TaskCompletionSource<int>().Task;
        this.done = 1;
        var n = Math.Min(this.first, count);
        for (var i = 0; i < n; i++) buffer[offset + i] = 1;
        return Task.FromResult(n);
    }

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
