namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public static partial class LinearSequentCalculus
{
    // Urquhart's semantics for relevant implication ("Semantics for relevant logics", 1972) in the semilattice of the
    // subsets of a two-element set under union. Pieces of information combine by union; a piece supports A ⊸ B when joined
    // with any support of A it supports B, and A ⊗ B when it is a support of A joined with one of B. A sequent holds when
    // joined supports of its hypotheses always support its goal, which every proof with contraction and exchange preserves.
    private static class SemilatticeModel
    {
        private const int Pieces = 4;
        private const int Supports = 1 << Pieces;
        private const int VariedAtoms = 3;

        // Whether some reading of the atoms breaks the sequent. A reading gives each atom a set of pieces, as a bit set;
        // atoms past the varied ones get the empty set, which can only miss a refutation.
        public static bool Refutes(LinearFormula[] context, LinearFormula goal)
        {
            var atoms = new Dictionary<string, int>();
            foreach (var formula in context.Append(goal))
            {
                AddAtoms(formula, atoms);
            }

            var readings = 1 << (Pieces * Math.Min(atoms.Count, VariedAtoms));
            for (var reading = 0; reading < readings; reading++)
            {
                var joined = 1;
                foreach (var formula in context)
                {
                    joined = Joined(joined, Support(formula, atoms, reading));
                }

                if ((joined & ~Support(goal, atoms, reading)) != 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddAtoms(LinearFormula formula, Dictionary<string, int> atoms)
        {
            switch (formula)
            {
                case LinearAtom atom:
                    atoms.TryAdd(atom.Name, atoms.Count);
                    break;
                case TensorFormula tensor:
                    AddAtoms(tensor.Left, atoms);
                    AddAtoms(tensor.Right, atoms);
                    break;
                case LollipopFormula implication:
                    AddAtoms(implication.Antecedent, atoms);
                    AddAtoms(implication.Consequent, atoms);
                    break;
            }
        }

        private static int Support(LinearFormula formula, Dictionary<string, int> atoms, int reading) => formula switch
        {
            LinearAtom atom => atoms[atom.Name] < VariedAtoms ? (reading >> (atoms[atom.Name] * Pieces)) & (Supports - 1) : 0,
            TensorFormula tensor => Joined(Support(tensor.Left, atoms, reading), Support(tensor.Right, atoms, reading)),
            LollipopFormula implication => Carrying(
                Support(implication.Antecedent, atoms, reading), Support(implication.Consequent, atoms, reading)),
            _ => throw new NotSupportedException("Unknown substructural formula."),
        };

        private static int Joined(int first, int second)
        {
            var joined = 0;
            for (var left = 0; left < Pieces; left++)
            {
                for (var right = 0; right < Pieces; right++)
                {
                    joined |= ((first >> left) & (second >> right) & 1) << (left | right);
                }
            }

            return joined;
        }

        private static int Carrying(int antecedent, int consequent)
        {
            var carrying = 0;
            for (var piece = 0; piece < Pieces; piece++)
            {
                if ((Joined(1 << piece, antecedent) & ~consequent) == 0)
                {
                    carrying |= 1 << piece;
                }
            }

            return carrying;
        }
    }
}
