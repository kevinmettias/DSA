using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Science.Chemistry;

// A complex is a whole side of a reaction, such as the 2A of 2A -> B, and the reactions are arrows between complexes. The
// linkage classes are the connected components of that graph with the directions dropped.
/// <summary>The deficiency-zero theorem's conditions, read off a reaction network.</summary>
public static class ReactionNetworkCrownLaws
{
    /// <summary>The deficiency δ = complexes − linkage classes − rank of the stoichiometric matrix.</summary>
    /// <param name="speciesCount">The number of species, positive.</param>
    /// <param name="reactions">Each reaction's reactant and product species, a species listed once per molecule.</param>
    /// <returns>The nonnegative network deficiency.</returns>
    public static int Deficiency(int speciesCount, IReadOnlyList<(int[] Reactants, int[] Products)> reactions)
    {
        ArgumentNullException.ThrowIfNull(reactions);
        var net = SignedIncidence.Of(speciesCount, reactions);
        var rows = Enumerable.Range(0, speciesCount)
            .Select(species => Enumerable.Range(0, reactions.Count).Select(reaction => (double)net[species, reaction]).ToArray());
        var graph = ComplexGraph.Of(reactions);

        return graph.Complexes - graph.LinkageClasses() - MatrixRank.Of([.. rows]);
    }

    /// <summary>Whether every reaction can be undone by some path of reactions.</summary>
    /// <param name="reactions">Each reaction's reactant and product species, a species listed once per molecule.</param>
    /// <returns>True when each linkage class is strongly connected.</returns>
    public static bool IsWeaklyReversible(IReadOnlyList<(int[] Reactants, int[] Products)> reactions)
    {
        ArgumentNullException.ThrowIfNull(reactions);
        var graph = ComplexGraph.Of(reactions);

        return graph.StrongClasses() == graph.LinkageClasses();
    }

    // The theorem is Feinberg, Horn and Jackson's. It is applied here and not proved: nothing integrates the rate equations.
    /// <summary>Whether the deficiency-zero theorem promises one stable equilibrium, whatever the rate constants are.</summary>
    /// <param name="speciesCount">The number of species, positive.</param>
    /// <param name="reactions">Each reaction's reactant and product species, a species listed once per molecule.</param>
    /// <returns>
    /// True when the deficiency is zero and the network is weakly reversible: under mass action, each set of positive
    /// states with the same conserved totals then holds exactly one equilibrium, and it is stable. False when the theorem
    /// does not promise that.
    /// </returns>
    public static bool GuaranteesUniqueStableEquilibrium(
        int speciesCount, IReadOnlyList<(int[] Reactants, int[] Products)> reactions) =>
        Deficiency(speciesCount, reactions) == 0 && IsWeaklyReversible(reactions);

    // The complexes, numbered in the order they first appear, and the reactions as arrows between them.
    private readonly record struct ComplexGraph(int Complexes, IReadOnlyList<(int From, int To)> Arrows)
        : ISuccessors<int, ListChildren<int>>
    {
        public static ComplexGraph Of(IReadOnlyList<(int[] Reactants, int[] Products)> reactions)
        {
            string[] sides = [.. reactions.SelectMany(reaction => new[] { Name(reaction.Reactants), Name(reaction.Products) })];
            string[] complexes = [.. sides.Distinct()];
            int[] ends = [.. sides.Select(side => Array.IndexOf(complexes, side))];

            return new(complexes.Length, [.. ends.Chunk(2).Select(arrow => (arrow[0], arrow[1]))]);
        }

        // One name per multiset of species, in whatever order it is listed.
        private static string Name(int[] species) => string.Join('+', species.Order());

        public ListChildren<int> Successors(int complex) =>
            new([.. Arrows.Where(arrow => arrow.From == complex).Select(arrow => arrow.To)]);

        public int LinkageClasses()
        {
            var classes = new DisjointSet(Complexes);

            foreach (var (from, to) in Arrows)
            {
                classes.Union(from, to);
            }

            return Enumerable.Range(0, Complexes).Count(complex => classes.Find(complex) == complex);
        }

        public int StrongClasses() =>
            StronglyConnectedComponents.TarjanDense<ComplexGraph, DenseRangeVertices, int, ListChildren<int>>(this, new(Complexes)).Count;
    }
}
