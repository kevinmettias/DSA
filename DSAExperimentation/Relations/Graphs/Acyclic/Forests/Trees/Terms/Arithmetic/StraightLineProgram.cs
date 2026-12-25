using System.Collections.Immutable;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// Formulas say what to work out and not what they have in common. A straight-line program is several formulas as one line of
// steps, where a part that stands in many places is one step that the others refer to. The parts of a step come before it,
// so the steps can be done in their order. Its length is the measure of algebraic complexity theory: how many operations it
// takes to work out these formulas together.
//
// Two parts are the same when they do the same operation on the same steps. No law is used, so a + b and b + a are two.
// Compiling takes time in the size of the formulas written out in full, where a shared part counts once for each place.
/// <summary>Several formulas compiled to one line of steps, each different part of them done once.</summary>
public sealed class StraightLineProgram
{
    private StraightLineProgram(ImmutableArray<StraightLineStep> steps, ImmutableArray<int> results) =>
        (Steps, Results) = (steps, results);

    /// <summary>The steps, in an order in which each comes after those that it refers to.</summary>
    public ImmutableArray<StraightLineStep> Steps { get; }

    /// <summary>The place of the step that gives the value of each formula.</summary>
    public ImmutableArray<int> Results { get; }

    /// <summary>Compiles formulas over the same inputs.</summary>
    /// <param name="formulas">The formulas.</param>
    /// <returns>The program that works all of them out.</returns>
    public static StraightLineProgram Of(IReadOnlyList<ArithmeticExpression> formulas)
    {
        ArgumentNullException.ThrowIfNull(formulas);
        var numbering = new Numbering();
        ImmutableArray<int> results = [.. formulas.Select(formula => formula.Fold(numbering))];

        return new([.. numbering.Steps], results);
    }

    /// <summary>Reads the steps in their order, each of them once.</summary>
    /// <typeparam name="TResult">What a step comes to.</typeparam>
    /// <param name="reading">What each operation comes to, given what its values came to.</param>
    /// <returns>What each formula comes to.</returns>
    public ImmutableArray<TResult> Read<TResult>(ArithmeticExpression.IReading<TResult> reading)
    {
        ArgumentNullException.ThrowIfNull(reading);
        var values = new TResult[Steps.Length];

        for (var place = 0; place < values.Length; place++)
        {
            var (operation, first, second) = Steps[place];

            values[place] = operation switch
            {
                ArithmeticOperation.Input => reading.Variable((int)first),
                ArithmeticOperation.Constant => reading.Constant(first),
                ArithmeticOperation.Add => reading.Sum(values[first], values[second]),
                ArithmeticOperation.Subtract => reading.Difference(values[first], values[second]),
                ArithmeticOperation.Multiply => reading.Product(values[first], values[second]),
                _ => reading.Quotient(values[first], values[second]),
            };
        }

        return [.. Results.Select(place => values[place])];
    }

    // Gives each different step the next place, and a step that was there before its old one.
    private sealed class Numbering : ArithmeticExpression.IReading<int>
    {
        private readonly Dictionary<StraightLineStep, int> _places = [];

        public List<StraightLineStep> Steps { get; } = [];

        public int Variable(int index) => PlaceOf(new(ArithmeticOperation.Input, index));

        public int Constant(long value) => PlaceOf(new(ArithmeticOperation.Constant, value));

        public int Sum(int left, int right) => PlaceOf(new(ArithmeticOperation.Add, left, right));

        public int Difference(int left, int right) => PlaceOf(new(ArithmeticOperation.Subtract, left, right));

        public int Product(int left, int right) => PlaceOf(new(ArithmeticOperation.Multiply, left, right));

        public int Quotient(int left, int right) => PlaceOf(new(ArithmeticOperation.Divide, left, right));

        private int PlaceOf(StraightLineStep step)
        {
            if (_places.TryGetValue(step, out var place))
            {
                return place;
            }

            Steps.Add(step);
            return _places[step] = Steps.Count - 1;
        }
    }
}
