using System.Reflection;

namespace DSAExperimentation.Benchmarks.Tests;

// MethodReferences reads IL by hand, and a mistake in its operand table would categorise
// benchmarks by the wrong code. The reader is strict - it throws on an undefined opcode or an
// instruction that overruns the body - so reading every method the categorisation can reach is
// the test that a misread operand fails, alongside bodies whose references are known.
public sealed partial class MethodReferencesTests
{
    [Fact]
    public void Of_MethodThatConstructsAndCalls_NamesTheConstructorAndTheCallee()
    {
        var references = MethodReferences.Of(MethodOf(nameof(Sample.ConstructsAndCalls)));

        Assert.Contains(references.Methods, method => method is ConstructorInfo { DeclaringType.Name: nameof(Sample) });
        Assert.Contains(references.Methods, method => method.Name == nameof(Sample.Callee));
    }

    // Every opcode shape the compiler emits occurs somewhere in these three assemblies - switch
    // jump tables of every length among them - so an operand read at the wrong size desynchronises
    // some body into an undefined opcode or an overrun, and the strict reader throws.
    [Fact]
    public void Of_EveryMethodTheCategorisationCanReach_ReadsEachBodyExactlyToItsEnd()
    {
        var unreadable = RepositoryMethods()
            .Select(method => (method, Error: Record.Exception(() => MethodReferences.Of(method))))
            .Where(read => read.Error is not null)
            .Select(read => read.Error!.Message)
            .ToList();

        Assert.True(unreadable.Count == 0, string.Join(Environment.NewLine, unreadable.Take(10)));
    }

    [Fact]
    public void Of_MethodWithNoBody_NamesNothing()
    {
        var references = MethodReferences.Of(typeof(IDisposable).GetMethod(nameof(IDisposable.Dispose))!);

        Assert.Empty(references.Methods);
        Assert.Empty(references.Types);
    }

    // Asking about a type runs nothing of it.
    [Fact]
    public void Of_ATypeThatIsOnlyAskedAbout_IsKeptApart()
    {
        var asks = MethodReferences.Of(MethodOf(nameof(Sample.AsksAboutAType)));

        Assert.Equal([typeof(Version)], asks.AskedAbout);
        Assert.DoesNotContain(typeof(Version), asks.Types);
        Assert.Empty(MethodReferences.Of(MethodOf(nameof(Sample.ConstructsAndCalls))).AskedAbout);
    }

    // One body sets up all static fields of a class, and each value names only its own.
    [Fact]
    public void OfTheValueOf_AStaticField_NamesWhatItsOwnValueNames()
    {
        Assert.Contains(typeof(Version), OwnersIn(MethodReferences.OfTheValueOf(FieldOf(nameof(Sample.First)))));
        Assert.DoesNotContain(typeof(Uri), OwnersIn(MethodReferences.OfTheValueOf(FieldOf(nameof(Sample.First)))));
        Assert.Contains(typeof(Uri), OwnersIn(MethodReferences.OfTheValueOf(FieldOf(nameof(Sample.Second)))));
        Assert.DoesNotContain(typeof(Version), OwnersIn(MethodReferences.OfTheValueOf(FieldOf(nameof(Sample.Second)))));
        Assert.Empty(MethodReferences.OfTheValueOf(FieldOf(nameof(Sample.Unset))).Methods);

        static IEnumerable<Type?> OwnersIn(MethodBodyReferences value) => value.Methods.Select(method => method.DeclaringType);
        static FieldInfo FieldOf(string name) => typeof(Sample).GetField(name, BindingFlags.NonPublic | BindingFlags.Static)!;
    }

    // A loop jumps back. A choice between two answers only jumps forward, past the one not taken.
    [Fact]
    public void Of_AMethodWithALoop_GoesBack()
    {
        Assert.True(MethodReferences.Of(MethodOf(nameof(Sample.CountsDown))).GoesBack);
        Assert.False(MethodReferences.Of(MethodOf(nameof(Sample.Callee))).GoesBack);
        Assert.False(MethodReferences.Of(MethodOf(nameof(Sample.ConstructsAndCalls))).GoesBack);
    }

    private static IEnumerable<MethodBase> RepositoryMethods()
    {
        const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var benchmarks = typeof(BenchmarkConfig).Assembly;
        var assemblies = benchmarks.GetReferencedAssemblies()
            .Where(name => name.Name?.StartsWith(nameof(DSAExperimentation), StringComparison.Ordinal) == true)
            .Select(System.Reflection.Assembly.Load)
            .Prepend(benchmarks);

        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .SelectMany(type => type.GetMethods(Declared).Cast<MethodBase>().Concat(type.GetConstructors(Declared)));
    }

    private static MethodInfo MethodOf(string name)
        => typeof(Sample).GetMethod(name, BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"{nameof(Sample)} has no method named {name}.");

    public sealed class Sample
    {
        internal static readonly Version First = new(1, 2);
        internal static readonly Uri Second = new("https://example.org");
        internal static readonly Version? Unset = null;

        public static int ConstructsAndCalls() => Callee(new Sample());

        public static bool AsksAboutAType() => typeof(Version).IsClass;

        public static int Callee(Sample? sample) => sample is null ? 0 : 1;

        public static int CountsDown(int from)
        {
            var steps = 0;

            while (from > 0)
            {
                from /= 2;
                steps++;
            }

            return steps;
        }
    }
}
