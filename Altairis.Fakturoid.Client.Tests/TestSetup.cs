global using System.Net.Http; // not among the implicit usings of .NET Framework
global using Altairis.Fakturoid.Client.Models;
global using Altairis.Fakturoid.Client.Proxies;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.Versioning;

// The default transport, its counters, the token store and the event source are process-wide: one test at a time.
[assembly: DoNotParallelize]

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// The base of the test classes: every test starts without a default transport, so the first context of the test sets its
/// settings and the handler counters start at 0.
/// </summary>
public abstract class TestBase {

    [TestInitialize]
    public void ResetDefaultTransport() => FakturoidDefaultTransport.ResetForTests();

}

/// <summary>
/// No test may reach a host outside this machine. Options never keep the production host (<see cref="TestOptions"/>), factory
/// pipelines always end in a <see cref="FakeHandler"/>, and behind that every https request of the process goes to a recording
/// proxy that answers CONNECT with 502. Loopback requests go directly to their <see cref="TestServer"/>.
/// </summary>
[TestClass]
public sealed class Guard {
    // The only CONNECT targets a test may cause: SAFE_08 (the API through the proxy) and GUARD_01.
    private static readonly string[] AllowedTunnels = { "127.0.0.1:9", "fakturoid.invalid:443" };

    internal static TestServer Proxy { get; private set; }

    [AssemblyInitialize]
    public static void StartProxy(TestContext context) {
        Proxy = new TestServer();
        foreach (var name in new[] { "HTTP_PROXY", "http_proxy", "ALL_PROXY", "all_proxy", "NO_PROXY", "no_proxy", "https_proxy" }) Environment.SetEnvironmentVariable(name, null);
        Environment.SetEnvironmentVariable("HTTPS_PROXY", Proxy.Root.AbsoluteUri);
#if NETFRAMEWORK
        // .NET Framework does not read the variables: local addresses go directly, everything else to the proxy.
        WebRequest.DefaultWebProxy = new WebProxy(Proxy.Root, BypassOnLocal: true);
#endif
    }

    [AssemblyCleanup]
    public static void CheckProxy() {
        var tunnels = Proxy.Connects;
        Proxy.Dispose();
        var unexpected = tunnels.Where(t => !AllowedTunnels.Contains(t)).ToArray();
        Assert.IsEmpty(unexpected, "A test tried to reach: " + string.Join(", ", unexpected));
        Assert.AreEqual(0, FakeHandler.Escaped, "A fake handler got a request for a host outside the tests.");
    }

}

/// <summary>
/// Options for the tests: never the production host, a client ID of their own (the token store is process-wide), no real waits.
/// </summary>
internal static class TestOptions {
    internal const string Agent = "FakturoidTests (dev@example.com)";
    internal const string Secret = "test-client-secret-7f3a";
    internal static readonly Uri FakeBase = new("https://fakturoid.invalid/api/v3/");
    private static int ids;

    internal static string NewClientId() => "client-" + Interlocked.Increment(ref ids).ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// For a <see cref="FakeHandler"/>: <c>https://fakturoid.invalid/api/v3/</c>, a reserved name that never resolves.
    /// </summary>
    internal static FakturoidContextOptions Fake(Action<FakturoidContextOptions> change = null) {
        var options = new FakturoidContextOptions {
            AccountName = "acc",
            ClientId = NewClientId(),
            ClientSecret = Secret,
            UserAgent = Agent,
            BaseAddress = FakeBase,
            Delay = (delay, cancellationToken) => Task.CompletedTask,
            Jitter = () => 1,
        };
        change?.Invoke(options);
        return options;
    }

    /// <summary>
    /// For a <see cref="TestServer"/>: its http address on 127.0.0.1, through the internal seam that allows http on a loopback address only.
    /// </summary>
    internal static FakturoidContextOptions For(TestServer server, Action<FakturoidContextOptions> change = null) => Fake(options => {
        options.BaseAddress = server.BaseAddress;
        options.AllowInsecureBaseAddress = true;
        change?.Invoke(options);
    });
}

/// <summary>
/// The library assembly this run loaded.
/// </summary>
internal static class Library {
    internal static readonly string TargetFramework = typeof(FakturoidContext).Assembly.GetCustomAttribute<TargetFrameworkAttribute>().FrameworkName;

    /// <summary>
    /// The framework of the add-on assembly this run loaded; it follows the same switch as the library's.
    /// </summary>
    internal static readonly string AddOnTargetFramework = typeof(FakturoidTelemetry).Assembly.GetCustomAttribute<TargetFrameworkAttribute>().FrameworkName;

    /// <summary>
    /// True for the netstandard2.0 assembly (runs 2 to 4), which recycles its handler; false for the net10.0 assembly.
    /// </summary>
    internal static bool IsNetStandard => TargetFramework.StartsWith(".NETStandard", StringComparison.Ordinal);
}

/// <summary>
/// Helpers that bound the waits of the tests and catch exceptions, so that a library bug fails a test instead of hanging the run.
/// </summary>
internal static class Wait {
    internal const int Bound = 30000;

    internal static async Task Within(this Task task, int milliseconds = Bound) {
        // The bound's timer is stopped as soon as the task ends, so it is not left among the timers TIME_04 counts.
        using (var stop = new CancellationTokenSource()) {
            var first = await Task.WhenAny(task, Task.Delay(milliseconds, stop.Token)).ConfigureAwait(false);
            stop.Cancel();
            if (first != task) throw new AssertFailedException("The call did not finish within " + milliseconds + " ms.");
        }
        await task.ConfigureAwait(false);
    }

    internal static async Task<T> Within<T>(this Task<T> task, int milliseconds = Bound) {
        await ((Task)task).Within(milliseconds).ConfigureAwait(false);
        return await task.ConfigureAwait(false);
    }

    /// <summary>
    /// Polls the condition every 5 ms until it holds; fails the test after <see cref="Bound"/>.
    /// </summary>
    internal static async Task Until(Func<bool> condition, int milliseconds = Bound) {
        for (var waited = 0; !condition(); waited += 5) {
            if (waited >= milliseconds) throw new AssertFailedException("The condition did not hold within " + milliseconds + " ms.");
            await Pause(5).ConfigureAwait(false);
        }
    }

    internal static async Task<Exception> Catch(Func<Task> call) {
        try {
            await call().ConfigureAwait(false);
            return null;
        } catch (Exception ex) {
            return ex;
        }
    }

    internal static Exception Catch(Action call) {
        try {
            call();
            return null;
        } catch (Exception ex) {
            return ex;
        }
    }

    // No token parameter on purpose (CA2016): the tests pause for themselves, not for the call under test.
    internal static Task Pause(int milliseconds) => Task.Delay(milliseconds);

    internal static Task<string> ReadString(HttpContent content) => content.ReadAsStringAsync();
}
