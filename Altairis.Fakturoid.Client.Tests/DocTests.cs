#if NET
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// DOC-01: every C# block of README.md compiles against the library. A block that is not meant to compile uses another fence language.
/// </summary>
[TestClass]
public sealed class DocTests : TestBase {
    private const string Prelude = """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        global using Altairis.Fakturoid.Client;
        global using Altairis.Fakturoid.Client.Models;
        global using Microsoft.Extensions.DependencyInjection;
        global using static Placeholders;

        // The names the blocks take from the text around them.
        public static class Placeholders {
            public static FakturoidContext context = null!;
            public static FakturoidContext userContext = null!;
            public static IServiceCollection services = null!;
            public static int subjectId, invoiceId, unpaidInvoiceId;
            public static string refreshToken = "";
            public static FakturoidContextOptions Options(string? accountName = null, string? refreshToken = null) => null!;
            public static FakturoidContext Connect(string accountName, string refreshToken) => null!;
        }
        """;

    private static readonly Regex Fence = new(@"^```csharp\r?\n(.*?)^```", RegexOptions.Singleline | RegexOptions.Multiline);
    private static readonly Regex UsingLine = new(@"^using\s+(static\s+)?[\w.]+(\s*=\s*[\w.<>,\s]+)?;\s*(//.*)?$");
    private static readonly Regex TypeFirst = new(@"^\s*((sealed|public|internal|static|abstract)\s+)*(class|record|struct|interface)\b");

    [TestMethod]
    [TestCategory("DOC-01")]
    public void DOC_01_ReadmeSnippetsCompile() {
        var readme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "README.md"));
        var blocks = Fence.Matches(readme).Select(m => m.Groups[1].Value).ToArray();
        Assert.IsGreaterThan(10, blocks.Length, "README.md holds no C# blocks.");

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator).Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)).ToArray();
        var options = new CSharpParseOptions(LanguageVersion.Latest);
        var prelude = CSharpSyntaxTree.ParseText(Prelude, options);

        // Blocks that only declare types are compiled with every other block, so that one block can use a class another one shows.
        var types = blocks.Where(b => TypeFirst.IsMatch(Split(b).Code)).Select(Source).Select(text => CSharpSyntaxTree.ParseText(text, options)).ToArray();
        var failures = new List<string>();
        for (var number = 0; number < blocks.Length; number++) {
            var text = Source(blocks[number]);
            var trees = new List<SyntaxTree> { prelude, CSharpSyntaxTree.ParseText(text, options) };
            if (!TypeFirst.IsMatch(Split(blocks[number]).Code)) trees.AddRange(types);
            var compilation = CSharpCompilation.Create("ReadmeBlock" + number, trees, references, new CSharpCompilationOptions(OutputKind.ConsoleApplication, nullableContextOptions: NullableContextOptions.Enable));
            foreach (var error in compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error && d.Id != "CS5001" && d.Location.SourceTree == trees[1])) {
                failures.Add("Block " + (number + 1) + " (" + blocks[number].TrimStart().Split('\n')[0].Trim() + "): " + error);
            }
        }
        Assert.IsEmpty(failures, string.Join(Environment.NewLine, failures));
    }

    // The block with its leading using lines first, as a file.
    private static string Source(string block) {
        var (usings, code) = Split(block);
        return usings + code;
    }

    private static (string Usings, string Code) Split(string block) {
        var lines = block.Replace("\r\n", "\n").Split('\n');
        var usings = new System.Text.StringBuilder();
        var index = 0;
        for (; index < lines.Length && (lines[index].Trim().Length == 0 || lines[index].StartsWith("//", StringComparison.Ordinal) || UsingLine.IsMatch(lines[index])); index++) {
            if (UsingLine.IsMatch(lines[index])) usings.Append(lines[index]).Append('\n');
        }
        return (usings.ToString(), string.Join("\n", lines.Skip(index)));
    }

    [TestMethod]
    [TestCategory("DOC-01")]
    public async Task DOC_01_ReadmeTokenTable_HoldsTheLibrariesKeys() {
        var readme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "README.md"));
        var width = int.Parse(Regex.Match(readme, @"CacheKey nvarchar\((\d+)\)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        var cache = new RecordingCache();
        foreach (var refreshToken in new[] { null, "refresh-doc" }) {
            using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
                o.AccessTokenCache = cache;
                o.RefreshToken = refreshToken;
                o.BaseAddress = new Uri("https://fakturoid.invalid/a/very/long/path/that/changes/the/hash/input/api/v3/");
            }));
            await context.GetAccessTokenAsync().AsTask().Within();
        }
        Assert.HasCount(2, cache.Entries);
        foreach (var key in cache.Entries.Keys) Assert.IsLessThanOrEqualTo(width, key.Length, key);
    }

}
#endif
