using System.Reflection;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// ASYNC-01 and ASYNC-02. The analyzers prove both at build time (CA2007 and RS0030 are errors in the library, on both target frameworks);
/// these tests check the behaviour and the public surface.
/// </summary>
[TestClass]
public sealed class AsyncTests : TestBase {

    [TestMethod]
    [TestCategory("ASYNC-01")]
    public void ASYNC_01_BlockingUnderASingleThreadedContext_DoesNotDeadlock() {
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                await Task.Delay(10, ct).ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        Assert.IsTrue(Blocked(() => context.GetAccountInfoAsync()), "a token request and an API request");
        Assert.IsTrue(Blocked(() => context.Subjects.SelectSingleAsync(3)), "an API request");
        Assert.IsTrue(Blocked(() => context.Invoices.DownloadPdfAsync(1, new CountingStream())), "a download");

        using var other = new FakturoidContext(handler, TestOptions.Fake());
        Assert.IsTrue(Blocked(() => Task.WhenAll(other.GetAccountInfoAsync(), other.GetAccountInfoAsync())), "a waiter of a token request");
        Assert.AreEqual(2, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("ASYNC-02")]
    public void ASYNC_02_NoSynchronousTwinOfAnAsyncMethod() {
        var offenders = new List<string>();
        foreach (var type in typeof(FakturoidContext).Assembly.GetExportedTypes()) {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (var method in methods.Where(m => !TimeTests.IsTaskLike(m.ReturnType))) {
                var parameters = method.GetParameters().Select(p => p.ParameterType).ToArray();
                var twin = methods.Any(a => a.Name == method.Name + "Async" && a.GetParameters().Select(p => p.ParameterType).Where(t => t != typeof(CancellationToken)).SequenceEqual(parameters));
                if (twin) offenders.Add(type.Name + "." + method.Name);
            }
        }
        Assert.IsEmpty(offenders, string.Join(", ", offenders));
    }

    // Runs the call on this thread under a context that never runs what is posted to it, as a UI thread blocked in Wait() would not;
    // a continuation that needs the context never runs, and the wait times out.
    private static bool Blocked(Func<Task> call) {
        var previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(new BlockedContext());
        try {
            return call().Wait(10000);
        } finally {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    private sealed class BlockedContext : SynchronizationContext {
        public override void Post(SendOrPostCallback d, object state) { }

        public override void Send(SendOrPostCallback d, object state) => throw new NotSupportedException();
    }

}
