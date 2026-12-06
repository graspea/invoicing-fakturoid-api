namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// PKG-02 (the run loaded the assembly the workflow step expects) and the guard that keeps every test on this machine.
/// PKG-01 and DI-01 are proven by scripts/check-nupkg.sh on the package.
/// </summary>
[TestClass]
public sealed class PackagingTests : TestBase {

    [TestMethod]
    [TestCategory("PKG-02")]
    public void PKG_02_Run_UsesTheExpectedAssembly() {
        // Each test step of the workflow names the library assembly its run must load; a stale or wrong build fails here.
        var expected = Environment.GetEnvironmentVariable("FAKTUROID_TEST_LIBRARY_TFM");
        if (string.IsNullOrEmpty(expected)) {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"))) Assert.Fail("FAKTUROID_TEST_LIBRARY_TFM is not set.");
            Assert.Inconclusive("FAKTUROID_TEST_LIBRARY_TFM is not set; the loaded library is " + Library.TargetFramework + ".");
        }
        var names = new Dictionary<string, string> {
            ["net10.0"] = ".NETCoreApp,Version=v10.0",
            ["netstandard2.0"] = ".NETStandard,Version=v2.0",
        };
        Assert.IsTrue(names.ContainsKey(expected), "Unknown FAKTUROID_TEST_LIBRARY_TFM: " + expected);
        Assert.AreEqual(names[expected], Library.TargetFramework);
    }

    [TestMethod]
    [TestCategory("PKG-02")]
    public void PKG_02_Run_UsesTheExpectedAddOnAssembly() {
        // The add-on follows the library's switch, so a run never mixes the net10.0 core with the netstandard2.0 add-on or the other way round.
        Assert.AreEqual(Library.TargetFramework, Library.AddOnTargetFramework);
        var expected = Environment.GetEnvironmentVariable("FAKTUROID_TEST_LIBRARY_TFM");
        if (string.IsNullOrEmpty(expected)) {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"))) Assert.Fail("FAKTUROID_TEST_LIBRARY_TFM is not set.");
            Assert.Inconclusive("FAKTUROID_TEST_LIBRARY_TFM is not set; the loaded add-on is " + Library.AddOnTargetFramework + ".");
        }
        var names = new Dictionary<string, string> {
            ["net10.0"] = ".NETCoreApp,Version=v10.0",
            ["netstandard2.0"] = ".NETStandard,Version=v2.0",
        };
        Assert.IsTrue(names.ContainsKey(expected), "Unknown FAKTUROID_TEST_LIBRARY_TFM: " + expected);
        Assert.AreEqual(names[expected], Library.AddOnTargetFramework);
    }

    [TestMethod]
    [TestCategory("GUARD")]
    public async Task GUARD_01_RequestToAnotherHost_EndsAtTheRecordingProxy() {
        var before = Guard.Proxy.Connects.Length;
        using var client = new HttpClient();
        var ex = await Wait.Catch(() => client.GetAsync(new Uri("https://fakturoid.invalid/guard")).Within());
        Assert.IsInstanceOfType<HttpRequestException>(ex);
        CollectionAssert.AreEqual(new[] { "fakturoid.invalid:443" }, Guard.Proxy.Connects.Skip(before).ToArray());
    }

}
