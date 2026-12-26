using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// Loops that do the same thing under other names. A computation belongs in the library once, and whoever needs it gives it
// its parts, so two such loops are one computation that nobody has named yet.
//
// A loop is read as its tokens, with every name replaced by the order in which it first appears and every member of
// something by one mark. Two loops are compared by the runs of five tokens they have in common, out of all that either has.
// Short loops are left out, because any two walks over a list look alike.
internal static class CopiedLoops
{
    private const int FewestTokens = 28;
    private const int RunLength = 5;
    private const double ShareOfACopy = 0.72;

    // A run that this many loops have says nothing about two of them, and counting its pairs would take most of the time.
    private const int EverywhereFrom = 400;

    public static IReadOnlyList<Copy> In(IEnumerable<SyntaxTree> trees)
    {
        var loops = trees.SelectMany(LoopsIn).Where(loop => loop.Runs.Count > 0).ToList();
        var having = new Dictionary<string, List<int>>();

        for (var place = 0; place < loops.Count; place++)
        {
            foreach (var run in loops[place].Runs.Keys)
            {
                (CollectionsMarshal.GetValueRefOrAddDefault(having, run, out _) ??= []).Add(place);
            }
        }

        var shared = new Dictionary<(int First, int Second), int>();

        foreach (var (run, places) in having.Where(entry => entry.Value.Count < EverywhereFrom))
        {
            for (var first = 0; first < places.Count; first++)
            {
                for (var second = first + 1; second < places.Count; second++)
                {
                    // Two loops of very different size cannot have enough in common.
                    if (!loops[places[first]].IsAsLongAs(loops[places[second]]))
                    {
                        continue;
                    }

                    var both = Math.Min(loops[places[first]].Runs[run], loops[places[second]].Runs[run]);
                    CollectionsMarshal.GetValueRefOrAddDefault(shared, (places[first], places[second]), out _) += both;
                }
            }
        }

        return [.. shared
            .Select(pair => (First: loops[pair.Key.First], Second: loops[pair.Key.Second], Both: pair.Value))
            .Where(pair => pair.Both >= ShareOfACopy * (pair.First.Size + pair.Second.Size - pair.Both))
            .Where(pair => !pair.First.Loops(pair.Second) && !pair.Second.Loops(pair.First))
            .Select(pair => new Copy(pair.First, pair.Second))
            .OrderBy(copy => copy.ToString(), StringComparer.Ordinal)];
    }

    private static IEnumerable<Loop> LoopsIn(SyntaxTree tree) =>
        tree.GetRoot().DescendantNodes()
            .Where(node => node is ForStatementSyntax or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax)
            .Select(node => new Loop(tree.FilePath, node, RunsIn([.. node.DescendantTokens()])));

    private static Dictionary<string, int> RunsIn(SyntaxToken[] tokens)
    {
        if (tokens.Length < FewestTokens)
        {
            return [];
        }

        var names = new Dictionary<string, int>();
        var written = tokens.Select((token, place) => Written(token, place > 0 && tokens[place - 1].IsKind(SyntaxKind.DotToken), names)).ToArray();

        return Enumerable.Range(0, written.Length - RunLength + 1)
            .CountBy(start => string.Join(' ', written.AsSpan(start, RunLength).ToArray()))
            .ToDictionary();
    }

    private static string Written(SyntaxToken token, bool isAMember, Dictionary<string, int> names)
    {
        if (!token.IsKind(SyntaxKind.IdentifierToken) || token.Text == "var")
        {
            return token.Text;
        }

        if (isAMember)
        {
            return ".m";
        }

        names.TryAdd(token.Text, names.Count);
        return $"v{names[token.Text]}";
    }

    internal sealed record Copy(Loop First, Loop Second)
    {
        // The two files, whichever comes first, by which an intended copy is listed.
        public (string One, string Other) Files =>
            string.CompareOrdinal(First.File, Second.File) <= 0 ? (First.File, Second.File) : (Second.File, First.File);

        public override string ToString() => $"{First} and {Second}";
    }

    internal sealed record Loop(string Path, SyntaxNode Node, Dictionary<string, int> Runs)
    {
        public string File => System.IO.Path.GetFileNameWithoutExtension(Path);

        public int Size { get; } = Runs.Values.Sum();

        public bool IsAsLongAs(Loop other) => Math.Min(Size, other.Size) >= ShareOfACopy * Math.Max(Size, other.Size);

        // Whether the other loop is a part of this one.
        public bool Loops(Loop other) => Node.SyntaxTree == other.Node.SyntaxTree && Node.Span.Contains(other.Node.Span);

        public override string ToString() => $"{File}:{Node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}";
    }
}
