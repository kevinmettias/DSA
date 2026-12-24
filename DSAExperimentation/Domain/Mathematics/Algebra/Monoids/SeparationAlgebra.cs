using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// A resource such as a piece of memory can be joined with another only when the two do not overlap, so joining is a
// commutative monoid that is not defined everywhere. The propositions about resources are the sets of them, and the join
// gives those a second conjunction beside the usual one. P * Q holds of a resource that splits into a part with P and a
// part with Q. It has a unit, but P * P differs from P, and P does not follow from P * Q: a resource can be neither
// copied nor forgotten. The wand answers to it as implication does to the usual conjunction: P * Q entails R exactly
// when P entails Q -* R.
//
// A command that works on resources is local when more resource than it needs neither disturbs it nor is disturbed. For
// a local command, {P} c {Q} gives {P * R} c {Q * R} for every R, the frame rule, and proofs about parts of a memory add up.
/// <summary>The propositions over a finite partial commutative monoid, with the conjunction that splits resources.</summary>
/// <typeparam name="TResource">The type of the resources.</typeparam>
public sealed class SeparationAlgebra<TResource>
    where TResource : notnull
{
    private readonly Dictionary<TResource, int> _places;
    private readonly int[,] _joined;

    /// <summary>Tabulates a monoid.</summary>
    /// <param name="resources">All resources, among them the unit.</param>
    /// <param name="unit">The resource that joins with every other and leaves it as it is.</param>
    /// <param name="join">Joins two resources. It says no when they cannot be joined.</param>
    /// <exception cref="ArgumentException">The join is not associative and commutative, has another unit, or leaves the list.</exception>
    public SeparationAlgebra(IReadOnlyList<TResource> resources, TResource unit, TryJoin join)
    {
        ArgumentNullException.ThrowIfNull(resources);
        ArgumentNullException.ThrowIfNull(join);
        Resources = resources;
        _places = resources.Select((resource, place) => (resource, place)).ToDictionary(pair => pair.resource, pair => pair.place);
        _joined = new int[resources.Count, resources.Count];
        foreach (var (left, right) in Pairs())
        {
            _joined[left, right] = !join(resources[left], resources[right], out var whole) ? -1
                : _places.TryGetValue(whole, out var place) ? place
                : throw new ArgumentException("Every join must be one of the resources.", nameof(join));
        }

        var one = _places[unit];
        if (Pairs().Any(pair => _joined[pair.Left, pair.Right] != _joined[pair.Right, pair.Left])
            || resources.Where((_, place) => _joined[one, place] != place).Any()
            || Pairs().Any(pair => resources.Where((_, third) =>
                Join(Join(pair.Left, pair.Right), third) != Join(pair.Left, Join(pair.Right, third))).Any()))
        {
            throw new ArgumentException("The join must be associative and commutative, and the unit must leave every resource as it is.", nameof(join));
        }

        Empty = Of(resource => _places[resource] == one);
        Anything = Of(_ => true);
    }

    /// <summary>Joins two resources that do not overlap.</summary>
    /// <param name="left">One resource.</param>
    /// <param name="right">The other.</param>
    /// <param name="whole">The two together, when they can be joined.</param>
    /// <returns>Whether they can be joined.</returns>
    public delegate bool TryJoin(TResource left, TResource right, out TResource whole);

    /// <summary>All resources. A proposition has one bit for each, in this order.</summary>
    public IReadOnlyList<TResource> Resources { get; }

    /// <summary>The proposition that there is nothing, the unit of the separating conjunction.</summary>
    public BigInteger Empty { get; }

    /// <summary>The proposition that always holds.</summary>
    public BigInteger Anything { get; }

    /// <summary>The proposition that a test decides.</summary>
    /// <param name="test">Says whether a resource has the property.</param>
    /// <returns>The set of the resources that have it.</returns>
    public BigInteger Of(Func<TResource, bool> test)
    {
        ArgumentNullException.ThrowIfNull(test);
        return Set(place => test(Resources[place]));
    }

    /// <summary>Whether a proposition holds of a resource.</summary>
    /// <param name="proposition">The proposition.</param>
    /// <param name="resource">The resource.</param>
    /// <returns>True when it holds.</returns>
    public bool Holds(BigInteger proposition, TResource resource) => Has(proposition, _places[resource]);

    /// <summary>Whether one proposition follows from another.</summary>
    /// <param name="premise">What is given.</param>
    /// <param name="conclusion">What should follow.</param>
    /// <returns>True when every resource with the one has the other.</returns>
    public static bool Entails(BigInteger premise, BigInteger conclusion) => (premise & ~conclusion).IsZero;

    /// <summary>The separating conjunction P * Q.</summary>
    /// <param name="left">What holds of one part.</param>
    /// <param name="right">What holds of the other part.</param>
    /// <returns>The resources that split into two such parts.</returns>
    public BigInteger Star(BigInteger left, BigInteger right)
    {
        var result = BigInteger.Zero;
        foreach (var (first, second) in Pairs())
        {
            if (_joined[first, second] >= 0 && Has(left, first) && Has(right, second))
            {
                result |= BigInteger.One << _joined[first, second];
            }
        }

        return result;
    }

    /// <summary>The separating implication P -* Q, the magic wand.</summary>
    /// <param name="given">What holds of the resource that is joined on.</param>
    /// <param name="result">What must hold of the whole.</param>
    /// <returns>The resources that give the result together with every resource that has what is given.</returns>
    public BigInteger Wand(BigInteger given, BigInteger result) => Set(place => Resources
        .Select((_, other) => other)
        .All(other => _joined[place, other] < 0 || !Has(given, other) || Has(result, _joined[place, other])));

    /// <summary>Whether a triple {P} c {Q} holds.</summary>
    /// <param name="before">What holds before the command.</param>
    /// <param name="command">The possible results from each resource, or null when it needs something that is not there.</param>
    /// <param name="after">What must hold after it.</param>
    /// <returns>True when the command never fails from P and always ends in Q.</returns>
    public bool IsTriple(BigInteger before, Func<TResource, IReadOnlyList<TResource>?> command, BigInteger after) =>
        Entails(before, WeakestBefore(command, after));

    /// <summary>The weakest proposition from which a command cannot fail and must end in another.</summary>
    /// <param name="command">The possible results from each resource, or null when it needs something that is not there.</param>
    /// <param name="after">What must hold after it.</param>
    /// <returns>The resources from which the command does so.</returns>
    public BigInteger WeakestBefore(Func<TResource, IReadOnlyList<TResource>?> command, BigInteger after)
    {
        ArgumentNullException.ThrowIfNull(command);
        return Of(resource => command(resource) is { } results && results.All(result => Holds(after, result)));
    }

    /// <summary>Whether a command is local, which makes the frame rule hold for it.</summary>
    /// <param name="command">The possible results from each resource, or null when it needs something that is not there.</param>
    /// <returns>
    /// True when a command that does not fail on a part does not fail on the whole either, and leaves the rest alone.
    /// </returns>
    public bool IsLocal(Func<TResource, IReadOnlyList<TResource>?> command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var results = Resources.Select(resource => command(resource)?.Select(result => _places[result]).ToArray()).ToArray();
        return Pairs().All(pair => _joined[pair.Left, pair.Right] < 0 || results[pair.Left] is not { } small
            || (results[_joined[pair.Left, pair.Right]] is { } large
                && large.All(result => small.Any(part => Join(part, pair.Right) == result))));
    }

    private static bool Has(BigInteger proposition, int place) => !(proposition >> place).IsEven;

    private int Join(int left, int right) => left < 0 || right < 0 ? -1 : _joined[left, right];

    private BigInteger Set(Func<int, bool> test) => Enumerable.Range(0, Resources.Count)
        .Where(test).Aggregate(BigInteger.Zero, (set, place) => set | (BigInteger.One << place));

    private IEnumerable<(int Left, int Right)> Pairs() =>
        from left in Enumerable.Range(0, Resources.Count) from right in Enumerable.Range(0, Resources.Count) select (left, right);
}
