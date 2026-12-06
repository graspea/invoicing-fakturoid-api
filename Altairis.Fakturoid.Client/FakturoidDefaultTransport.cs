using System.Diagnostics;
using System.Globalization;
#if !NET
using System.Runtime.CompilerServices;
#endif

namespace Altairis.Fakturoid.Client;

/// <summary>
/// The HTTP transport of the contexts and static calls that get none of their own: one per process, created on first use and never disposed.
/// Its connections are retired after <see cref="FakturoidContextOptions.ConnectionLifetime"/>, so a new connection resolves DNS again; the first user
/// sets that and <see cref="FakturoidContextOptions.MaxConnectionsPerServer"/> for the whole process.
/// Cookies and automatic redirects are off; proxy, TLS and decompression stay as the host has them, and no process-wide networking setting is written
/// except the connection limit of the API host on .NET Framework (see <see cref="FakturoidContextOptions.MaxConnectionsPerServer"/>).
/// </summary>
internal static class FakturoidDefaultTransport {
    private static readonly object Gate = new();
    private static bool configured;
    private static TimeSpan lifetime;
    private static int? maxConnections;

    /// <summary>
    /// The number of primary handlers created since the start (or the last <see cref="ResetForTests"/>).
    /// </summary>
    internal static int HandlersCreated;

    /// <summary>
    /// The number of primary handlers disposed since the start (or the last <see cref="ResetForTests"/>).
    /// </summary>
    internal static int HandlersDisposed;

    /// <summary>
    /// The clock of the handler recycling of the netstandard2.0 assembly, in <see cref="Stopwatch"/> ticks; the tests replace it.
    /// </summary>
    internal static Func<long> Ticks = Stopwatch.GetTimestamp;

    /// <summary>
    /// Records the settings of the first user. A later user with other settings is refused, so the process never gets a second transport.
    /// </summary>
    /// <param name="connectionLifetime">The connection lifetime.</param>
    /// <param name="maxConnectionsPerServer">The connection bound; null for the default.</param>
    /// <exception cref="ArgumentException">The transport was created with other settings.</exception>
    internal static void Use(TimeSpan connectionLifetime, int? maxConnectionsPerServer) {
        lock (Gate) {
            if (!configured) {
                configured = true;
                lifetime = connectionLifetime;
                maxConnections = maxConnectionsPerServer;
                return;
            }
            if (lifetime != connectionLifetime) {
                throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The default transport of this process was created with ConnectionLifetime {0}, not {1}.", lifetime, connectionLifetime), nameof(FakturoidContextOptions.ConnectionLifetime));
            }
            if (maxConnections != maxConnectionsPerServer) {
                throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The default transport of this process was created with MaxConnectionsPerServer {0}, not {1}.", maxConnections?.ToString(CultureInfo.InvariantCulture) ?? "null", maxConnectionsPerServer?.ToString(CultureInfo.InvariantCulture) ?? "null"), nameof(FakturoidContextOptions.MaxConnectionsPerServer));
            }
        }
    }

#if NET
    private static HttpClient client;

    /// <summary>
    /// Gives the client for one operation. <see cref="SocketsHttpHandler"/> retires its connections by itself, so there is no lease to return.
    /// </summary>
    /// <param name="lease">Always null.</param>
    /// <returns>The shared client.</returns>
    internal static HttpClient Rent(out IDisposable lease) {
        lease = null;
        lock (Gate) {
            if (client == null) {
#pragma warning disable RS0030 // the one place that creates a primary handler (BannedSymbols.txt)
                client = new HttpClient(new SocketsHttpHandler {
                    PooledConnectionLifetime = lifetime,
                    MaxConnectionsPerServer = maxConnections ?? 20,
                    UseCookies = false,
                    AllowAutoRedirect = false,
                }) { Timeout = Timeout.InfiniteTimeSpan };
#pragma warning restore RS0030
                HandlersCreated++;
            }
            return client;
        }
    }

    /// <summary>
    /// Forgets the settings and the client, disposes it and sets the counters to zero. Only the tests call it.
    /// </summary>
    internal static void ResetForTests() {
        HttpClient forgotten;
        lock (Gate) {
            configured = false;
            maxConnections = null;
            forgotten = client;
            client = null;
        }
        forgotten?.Dispose();
        HandlersCreated = 0;
        HandlersDisposed = 0;
        Ticks = Stopwatch.GetTimestamp;
    }
#else
    // On .NET Framework no connection limit is set unless the option is; the System.Net.Http 4.2.0.0 of apps for 4.6.1 to 4.7.1 still writes its own on every request.
    private static readonly bool OnNetFramework = typeof(object).Assembly.GetName().Name == "mscorlib";
    private static Lease current;

    /// <summary>
    /// Gives the client for one operation. <see cref="HttpClientHandler"/> never retires a busy connection, so the handler itself is recycled:
    /// the first rent after the lifetime starts a new one, and the old one is disposed when the last operation that rented it returns its lease.
    /// </summary>
    /// <param name="lease">The lease to dispose when the operation ends.</param>
    /// <returns>The client of the current handler.</returns>
    internal static HttpClient Rent(out IDisposable lease) {
        Lease rented, retired = null;
        lock (Gate) {
            var now = Ticks();
            if (current == null || now - current.Created >= (long)(lifetime.TotalSeconds * Stopwatch.Frequency)) {
                if (current != null) {
                    current.Retired = true;
                    if (current.InFlight == 0) retired = current;
                }
                current = new Lease(CreateClient(), now);
                HandlersCreated++;
            }
            current.InFlight++;
            rented = current;
        }
        retired?.Close();
        lease = rented;
        return rented.Client;
    }

    /// <summary>
    /// Forgets the settings and the current handler, disposes it and sets the counters to zero. Only the tests call it.
    /// </summary>
    internal static void ResetForTests() {
        Lease forgotten;
        lock (Gate) {
            configured = false;
            maxConnections = null;
            forgotten = current;
            current = null;
        }
        forgotten?.Close();
        HandlersCreated = 0;
        HandlersDisposed = 0;
        Ticks = Stopwatch.GetTimestamp;
    }

    private static HttpClient CreateClient() {
#pragma warning disable RS0030 // the one place that creates a primary handler (BannedSymbols.txt)
        var handler = new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false };
        var max = maxConnections ?? (OnNetFramework ? (int?)null : 20);
        if (max != null) SetMaxConnections(handler, max.Value);
        var created = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
#pragma warning restore RS0030
        return created;
    }

    // A method of its own, so that a runtime without the property fails only for a host that set the option.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void SetMaxConnections(HttpClientHandler handler, int value) => handler.MaxConnectionsPerServer = value;

    /// <summary>
    /// One handler of the recycling. Each counts the operations that rented it, so an operation that outlives any number of recycles returns to its own.
    /// </summary>
    private sealed class Lease : IDisposable {
        internal readonly HttpClient Client;
        internal readonly long Created;
        internal int InFlight;
        internal bool Retired;
        private int closed;

        internal Lease(HttpClient client, long created) {
            this.Client = client;
            this.Created = created;
        }

        /// <summary>
        /// Returns one rent; the last return of a retired lease disposes its handler.
        /// </summary>
        public void Dispose() {
            bool last;
            lock (Gate) {
                this.InFlight--;
                last = this.Retired && this.InFlight == 0;
            }
            if (last) this.Close();
        }

        internal void Close() {
            if (Interlocked.Exchange(ref this.closed, 1) != 0) return;
            this.Client.Dispose();
            Interlocked.Increment(ref HandlersDisposed);
        }
    }
#endif
}
