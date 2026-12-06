using System.Diagnostics.Tracing;
using System.Reflection;
using System.Text;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// OTEL-05: the observer seam of the core only gains members within 3.x. The snapshot in Baselines/ObserverSeam.txt lists the public and protected surface of the
/// seam types; a removed or changed line fails the test, an added one is listed in the test output. The hook guard keeps a failing observer from changing a call.
/// </summary>
[TestClass]
public sealed class ObserverSeamTests : TestBase {

    private static readonly Type[] SeamTypes = {
        typeof(FakturoidObserver), typeof(FakturoidOperation), typeof(FakturoidRetry), typeof(FakturoidTokenRequest), typeof(FakturoidTokenCacheFailure),
    };

    public TestContext TestContext { get; set; }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Seam_MatchesTheCheckedInSnapshot() {
        var expected = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Baselines", "ObserverSeam.txt")).Where(l => l.Length > 0).ToArray();
        var actual = Describe();
        Assert.IsNotEmpty(expected, "The snapshot is empty.");

        var removed = expected.Except(actual).ToArray();
        var added = actual.Except(expected).ToArray();
        if (added.Length > 0) this.TestContext.WriteLine("Added to the seam (append to Baselines/ObserverSeam.txt):" + Environment.NewLine + string.Join(Environment.NewLine, added));
        Assert.IsEmpty(removed, "Removed or changed in the seam; within 3.x it only gains members:" + Environment.NewLine + string.Join(Environment.NewLine, removed)
            + Environment.NewLine + "Actual surface:" + Environment.NewLine + string.Join(Environment.NewLine, actual));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Seam_HasNoEnumTaskOrPublicSetter() {
        var problems = new List<string>();
        foreach (var type in SeamTypes) {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)) {
                if (property.SetMethod != null && (property.SetMethod.IsPublic || property.SetMethod.IsFamily)) problems.Add(type.Name + "." + property.Name + " has a setter");
            }
            foreach (var used in Used(type)) {
                if (Unwrap(used) is { } t && (t.IsEnum || typeof(Task).IsAssignableFrom(t))) problems.Add(type.Name + " uses " + t.Name);
            }
        }
        var observer = typeof(FakturoidContextOptions).GetProperty(nameof(FakturoidContextOptions.Observer));
        Assert.AreEqual(typeof(FakturoidObserver), observer.PropertyType);
        Assert.IsEmpty(problems, string.Join(", ", problems));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_PayloadsAndHooks_AreSealedOrAbstractWithInternalConstructors() {
        Assert.IsTrue(typeof(FakturoidObserver).IsAbstract);
        foreach (var type in SeamTypes.Skip(1)) {
            Assert.IsTrue(type.IsSealed, type.Name + " is sealed");
            Assert.IsEmpty(type.GetConstructors(BindingFlags.Public | BindingFlags.Instance), type.Name + " has no public constructor");
        }
        Assert.IsEmpty(typeof(FakturoidObserver).GetConstructors(BindingFlags.Public | BindingFlags.Instance));
        foreach (var hook in typeof(FakturoidObserver).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)) Assert.IsTrue(hook.IsVirtual && !hook.IsAbstract, hook.Name + " is a virtual no-op");
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Options_CopyTheObserver() {
        var observer = new RecordingObserver();
        var options = TestOptions.Fake(o => o.Observer = observer);
        Assert.AreSame(observer, FakturoidContextOptions.Validate(options, OptionsUse.Context).Observer);
        Assert.AreSame(observer, FakturoidContextOptions.Validate(options, OptionsUse.CurrentUser).Observer);
        Assert.IsNull(FakturoidContextOptions.Validate(TestOptions.Fake(), OptionsUse.Context).Observer);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Guard_NullObserver_DoesNothing() {
        Assert.IsNull(FakturoidObserverGuard.OperationStarting(null, new FakturoidOperation()));
        Assert.IsNull(FakturoidObserverGuard.TokenRequestStarting(null, new FakturoidTokenRequest("client_credentials")));
        FakturoidObserverGuard.RetryScheduled(null, null, null, null);
        FakturoidObserverGuard.OperationEnded(null, null, null);
        FakturoidObserverGuard.TokenRequestEnded(null, null, null);
        FakturoidObserverGuard.TokenCacheFailed(null, null);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Guard_PassesPayloadsAndStateToTheHooks() {
        var observer = new RecordingObserver();
        var operation = new FakturoidOperation { NameFactory = () => "GET user.json" };
        var request = new FakturoidTokenRequest("refresh_token");
        var retry = new FakturoidRetry(1, "503", TimeSpan.FromSeconds(2), "back_off");
        var failure = new FakturoidTokenCacheFailure("get", "System.InvalidOperationException");

        var state = FakturoidObserverGuard.OperationStarting(observer, operation);
        FakturoidObserverGuard.RetryScheduled(observer, operation, state, retry);
        FakturoidObserverGuard.OperationEnded(observer, operation, state);
        var tokenState = FakturoidObserverGuard.TokenRequestStarting(observer, request);
        FakturoidObserverGuard.TokenRequestEnded(observer, request, tokenState);
        FakturoidObserverGuard.TokenCacheFailed(observer, failure);

        CollectionAssert.AreEqual(new[] { "OperationStarting", "RetryScheduled", "OperationEnded", "TokenRequestStarting", "TokenRequestEnded", "TokenCacheFailed" }, observer.Calls);
        Assert.AreEqual("GET user.json", operation.Name);
        Assert.AreSame(state, observer.StateSeen);
        Assert.AreSame(tokenState, observer.TokenStateSeen);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Guard_AThrowingHook_IsCaughtAndWritesEvent8() {
        using var events = new EventCollector();
        var observer = new ThrowingObserver();
        var operation = new FakturoidOperation();
        var request = new FakturoidTokenRequest("client_credentials");

        Assert.IsNull(FakturoidObserverGuard.OperationStarting(observer, operation));
        FakturoidObserverGuard.RetryScheduled(observer, operation, null, null);
        FakturoidObserverGuard.OperationEnded(observer, operation, null);
        Assert.IsNull(FakturoidObserverGuard.TokenRequestStarting(observer, request));
        FakturoidObserverGuard.TokenRequestEnded(observer, request, null);
        FakturoidObserverGuard.TokenCacheFailed(observer, null);

        var written = events.Take().Where(e => e.Id == 8).ToArray();
        CollectionAssert.AreEqual(
            new[] { "OperationStarting", "RetryScheduled", "OperationEnded", "TokenRequestStarting", "TokenRequestEnded", "TokenCacheFailed" },
            written.Select(e => (string)e.Payload[0]).ToArray());
        Assert.IsTrue(written.All(e => e.Level == EventLevel.Informational && (string)e.Payload[1] == typeof(InvalidOperationException).FullName));
    }

    private static string[] Describe() {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var lines = new List<string>();
        foreach (var type in SeamTypes) {
            lines.Add("type " + type.Name + " : " + (type.IsAbstract ? "abstract" : type.IsSealed ? "sealed" : "open") + " class");
            foreach (var c in type.GetConstructors(All).Where(c => c.IsPublic || c.IsFamily)) lines.Add(type.Name + " ctor " + Access(c) + " (" + Parameters(c) + ")");
            foreach (var p in type.GetProperties(All)) {
                var accessors = new[] { (p.GetMethod, "get"), (p.SetMethod, "set") }.Where(a => a.Item1 != null && (a.Item1.IsPublic || a.Item1.IsFamily)).Select(a => (a.Item1.IsFamily ? "protected " : "") + a.Item2).ToArray();
                if (accessors.Length > 0) lines.Add(type.Name + " property " + Name(p.PropertyType) + " " + p.Name + " { " + string.Join("; ", accessors) + "; }");
            }
            foreach (var m in type.GetMethods(All).Where(m => !m.IsSpecialName && (m.IsPublic || m.IsFamily))) {
                lines.Add(type.Name + " method " + Access(m) + (m.IsVirtual ? " virtual" : "") + " " + Name(m.ReturnType) + " " + m.Name + "(" + Parameters(m) + ")");
            }
        }
        var observer = typeof(FakturoidContextOptions).GetProperty(nameof(FakturoidContextOptions.Observer));
        lines.Add("FakturoidContextOptions property " + Name(observer.PropertyType) + " Observer { get; set; }");
        return lines.ToArray();
    }

    private static string Access(MethodBase m) => m.IsPublic ? "public" : "protected";

    private static string Parameters(MethodBase m) => string.Join(", ", m.GetParameters().Select(p => Name(p.ParameterType) + " " + p.Name));

    private static string Name(Type t) => Nullable.GetUnderlyingType(t) is { } inner ? Name(inner) + "?" : t.Name.ToLowerInvariant() switch {
        "string" => "string", "int32" => "int", "boolean" => "bool", "object" => "object", "void" => "void", _ => t.Name,
    };

    private static IEnumerable<Type> Used(Type type) {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var p in type.GetProperties(All)) yield return p.PropertyType;
        foreach (var m in type.GetMethods(All).Where(m => !m.IsSpecialName)) {
            yield return m.ReturnType;
            foreach (var parameter in m.GetParameters()) yield return parameter.ParameterType;
        }
        foreach (var c in type.GetConstructors(All)) foreach (var parameter in c.GetParameters()) yield return parameter.ParameterType;
    }

    private static Type Unwrap(Type t) => Nullable.GetUnderlyingType(t) ?? t;

    private sealed class RecordingObserver : FakturoidObserver {
        internal List<string> CallList { get; } = new();
        internal string[] Calls => this.CallList.ToArray();
        internal object StateSeen { get; private set; }
        internal object TokenStateSeen { get; private set; }

        public override object OperationStarting(FakturoidOperation operation) { this.CallList.Add(nameof(OperationStarting)); return new object(); }
        public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) { this.CallList.Add(nameof(RetryScheduled)); }
        public override void OperationEnded(FakturoidOperation operation, object state) { this.CallList.Add(nameof(OperationEnded)); this.StateSeen = state; }
        public override object TokenRequestStarting(FakturoidTokenRequest request) { this.CallList.Add(nameof(TokenRequestStarting)); return new object(); }
        public override void TokenRequestEnded(FakturoidTokenRequest request, object state) { this.CallList.Add(nameof(TokenRequestEnded)); this.TokenStateSeen = state; }
        public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) { this.CallList.Add(nameof(TokenCacheFailed)); }
    }

    private sealed class ThrowingObserver : FakturoidObserver {
        public override object OperationStarting(FakturoidOperation operation) => throw new InvalidOperationException();
        public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) => throw new InvalidOperationException();
        public override void OperationEnded(FakturoidOperation operation, object state) => throw new InvalidOperationException();
        public override object TokenRequestStarting(FakturoidTokenRequest request) => throw new InvalidOperationException();
        public override void TokenRequestEnded(FakturoidTokenRequest request, object state) => throw new InvalidOperationException();
        public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) => throw new InvalidOperationException();
    }

}
