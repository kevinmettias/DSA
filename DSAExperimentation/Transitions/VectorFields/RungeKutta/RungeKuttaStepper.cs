namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

// One step of any explicit method. The looks at the field are kept, so that a step tried again from the same
// point, shorter, does not look there twice, nor the next step where this one has looked last.
internal sealed class RungeKuttaStepper<TTableau, TField>(TField field)
    where TTableau : struct, IButcherTableau
    where TField : ITimeVaryingField
{
    private readonly double[][] _stages = [.. Enumerable.Range(0, TTableau.Times.Length).Select(_ => new double[field.Dimension])];
    private readonly double[] _point = new double[field.Dimension];
    private bool _isFirstKnown;

    public int Evaluations { get; private set; }

    public void Step(double time, double[] state, double step, double[] next)
    {
        var shares = TTableau.Shares;

        for (var stage = 0; stage < _stages.Length; stage++)
        {
            if (stage > 0 || !_isFirstKnown)
            {
                Mix(state, step, shares[..stage], _point);
                field.Velocity(time + (TTableau.Times[stage] * step), _point, _stages[stage]);
                Evaluations++;
            }

            shares = shares[stage..];
        }

        _isFirstKnown = true;
        Mix(state, step, TTableau.Weights, next);
    }

    // To be told when the next step goes on from where this one ended.
    public void Accept()
    {
        _isFirstKnown = TTableau.EndsWhereTheNextBegins;
        (_stages[0], _stages[^1]) = (_stages[^1], _stages[0]);
    }

    public void Mix(ReadOnlySpan<double> state, double step, ReadOnlySpan<double> weights, Span<double> target)
    {
        state.CopyTo(target);

        for (var stage = 0; stage < weights.Length; stage++)
        {
            var factor = step * weights[stage];

            for (var index = 0; index < target.Length && factor != 0; index++)
            {
                target[index] += factor * _stages[stage][index];
            }
        }
    }
}
