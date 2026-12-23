namespace DSAExperimentation.Algorithms.Sequences.Decoding;

// A trellis: the same states repeated once per step, every state of one step joined to every state of the
// next. A path takes one state a step and scores the sum of what it enters and what it moves along, so a
// product of probabilities is stated as the sum of their logarithms. What the first step costs to enter is
// the first step's Enter, an initial distribution included.
/// <summary>A layered graph of states over steps, with additive scores.</summary>
public interface ITrellis
{
    /// <summary>The number of steps.</summary>
    int StepCount { get; }

    /// <summary>The number of states at every step.</summary>
    int StateCount { get; }

    /// <summary>The score of being in a state at a step.</summary>
    /// <param name="step">The step, from 0.</param>
    /// <param name="state">The state, from 0.</param>
    /// <returns>The score, larger being better.</returns>
    double Enter(int step, int state);

    /// <summary>The score of moving between states in consecutive steps.</summary>
    /// <param name="from">The state left.</param>
    /// <param name="to">The state moved to.</param>
    /// <returns>The score, larger being better.</returns>
    double Move(int from, int to);
}
