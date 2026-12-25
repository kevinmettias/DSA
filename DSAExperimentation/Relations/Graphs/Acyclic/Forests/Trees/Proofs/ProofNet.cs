using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>A formula of multiplicative linear logic with negation only at the atoms.</summary>
public abstract record MultiplicativeFormula;

/// <summary>An atom or its negation.</summary>
/// <param name="Name">The atom's name.</param>
/// <param name="IsNegated">Whether it is the negation.</param>
public sealed record MultiplicativeLiteral(string Name, bool IsNegated = false) : MultiplicativeFormula;

/// <summary>The conjunction A ⊗ B, both parts of which are made from separate resources.</summary>
/// <param name="Left">The left part.</param>
/// <param name="Right">The right part.</param>
public sealed record MultiplicativeTensor(MultiplicativeFormula Left, MultiplicativeFormula Right) : MultiplicativeFormula;

/// <summary>The disjunction A ⅋ B, the negation of a tensor of negations.</summary>
/// <param name="Left">The left part.</param>
/// <param name="Right">The right part.</param>
public sealed record MultiplicativePar(MultiplicativeFormula Left, MultiplicativeFormula Right) : MultiplicativeFormula;

// Proofs in the sequent calculus that differ only in the order of independent steps are one proof net: the trees of the
// formulas and a link between each atom and the negated one it is used up with. Not every choice of links is a proof. It is one
// when, however each ⅋ keeps the edge to only one of its parts, what is left is a tree (Danos and Regnier 1989). Trying the
// choices takes exponential time. Instead edges are contracted: those of links and of ⊗ at once, and the two of a ⅋ when both
// lead to the same point. A net is right exactly when that ends in one point without closing a circle (Danos 1990).
/// <summary>Proof nets of multiplicative linear logic.</summary>
public static class ProofNet
{
    /// <summary>The multiplicative formula that says the same as a linear formula, or its negation.</summary>
    /// <param name="formula">The linear formula.</param>
    /// <param name="isNegated">Whether to negate it.</param>
    /// <returns>The formula; an implication A ⊸ B becomes ¬A ⅋ B.</returns>
    public static MultiplicativeFormula Of(LinearFormula formula, bool isNegated = false) => formula switch
    {
        LinearAtom atom => new MultiplicativeLiteral(atom.Name, isNegated),
        TensorFormula tensor when isNegated => new MultiplicativePar(Of(tensor.Left, true), Of(tensor.Right, true)),
        TensorFormula tensor => new MultiplicativeTensor(Of(tensor.Left), Of(tensor.Right)),
        LollipopFormula implication when isNegated => new MultiplicativeTensor(Of(implication.Antecedent), Of(implication.Consequent, true)),
        LollipopFormula implication => new MultiplicativePar(Of(implication.Antecedent, true), Of(implication.Consequent)),
        _ => throw new ArgumentException("Unknown formula.", nameof(formula)),
    };

    /// <summary>Whether links between the literals of some formulas are a proof of them.</summary>
    /// <param name="conclusions">The formulas, at least one of which is to hold in the sense of ⅋.</param>
    /// <param name="partners">For each literal, counted from left to right, the one it is linked to.</param>
    /// <returns>True when the links make a proof net.</returns>
    public static bool IsProof(IReadOnlyList<MultiplicativeFormula> conclusions, IReadOnlyList<int> partners)
    {
        ArgumentNullException.ThrowIfNull(partners);
        var net = new Structure(conclusions);
        return partners.Count == net.Literals.Count
            && partners.Select((partner, literal) => partner >= 0 && partner < partners.Count && partners[partner] == literal
                && net.Literals[partner].Formula == Negated(net.Literals[literal].Formula)).All(fits => fits)
            && net.ContractsToAPoint(partners);
    }

    // Each literal is linked to some later one that negates it, so all the pairings are tried.
    /// <summary>Finds a proof net for some formulas.</summary>
    /// <param name="conclusions">The formulas.</param>
    /// <returns>For each literal, counted from left to right, the one it is linked to; null when the formulas have no proof.</returns>
    public static int[]? Find(IReadOnlyList<MultiplicativeFormula> conclusions)
    {
        var net = new Structure(conclusions);
        var partners = Enumerable.Repeat(-1, net.Literals.Count).ToArray();
        return Link() ? partners : null;

        bool Link()
        {
            var literal = Array.IndexOf(partners, -1);

            if (literal < 0)
            {
                return net.ContractsToAPoint(partners);
            }

            for (var partner = literal + 1; partner < partners.Length; partner++)
            {
                if (partners[partner] >= 0 || net.Literals[partner].Formula != Negated(net.Literals[literal].Formula))
                {
                    continue;
                }

                (partners[literal], partners[partner]) = (partner, literal);

                if (Link())
                {
                    return true;
                }

                (partners[literal], partners[partner]) = (-1, -1);
            }

            return false;
        }
    }

    private static MultiplicativeLiteral Negated(MultiplicativeLiteral literal) => literal with { IsNegated = !literal.IsNegated };

    // The trees of the formulas, with a number for each occurrence of a part.
    private sealed class Structure
    {
        private readonly List<(int Whole, int Left, int Right)> _tensors = [];
        private readonly List<(int Whole, int Left, int Right)> _pars = [];
        private int _parts;

        public Structure(IReadOnlyList<MultiplicativeFormula> conclusions)
        {
            ArgumentNullException.ThrowIfNull(conclusions);

            foreach (var conclusion in conclusions)
            {
                Add(conclusion);
            }
        }

        public List<(int Part, MultiplicativeLiteral Formula)> Literals { get; } = [];

        public bool ContractsToAPoint(IReadOnlyList<int> partners)
        {
            var points = new DisjointSet(_parts);
            var left = _parts;
            var isTree = Enumerable.Range(0, partners.Count).Where(literal => literal < partners[literal])
                    .All(literal => Contract(Literals[literal].Part, Literals[partners[literal]].Part))
                && _tensors.TrueForAll(tensor => Contract(tensor.Whole, tensor.Left) && Contract(tensor.Whole, tensor.Right));
            var pending = _pars.ToList();

            while (isTree && pending.FindIndex(par => points.IsConnected(par.Left, par.Right)) is >= 0 and var ready)
            {
                isTree = Contract(pending[ready].Whole, pending[ready].Left);
                pending.RemoveAt(ready);
            }

            return isTree && pending.Count == 0 && left == 1;

            // An edge within a point closes a circle.
            bool Contract(int first, int second)
            {
                if (points.IsConnected(first, second))
                {
                    return false;
                }

                points.Union(first, second);
                left--;
                return true;
            }
        }

        private int Add(MultiplicativeFormula formula)
        {
            var part = _parts++;

            switch (formula)
            {
                case MultiplicativeLiteral literal:
                    Literals.Add((part, literal));
                    break;
                case MultiplicativeTensor tensor:
                    _tensors.Add((part, Add(tensor.Left), Add(tensor.Right)));
                    break;
                case MultiplicativePar par:
                    _pars.Add((part, Add(par.Left), Add(par.Right)));
                    break;
                default:
                    throw new ArgumentException("Unknown formula.", nameof(formula));
            }

            return part;
        }
    }
}
