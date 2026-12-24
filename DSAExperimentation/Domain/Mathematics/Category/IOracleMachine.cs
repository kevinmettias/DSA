namespace DSAExperimentation.Domain.Mathematics.Category;

// Turing's machine with an oracle ("Systems of Logic Based on Ordinals", 1939), the model behind "computable from": whatever set is
// put in as the oracle, decidable or not, the machine works the same, so one asks what can be decided given that set.
/// <summary>A Turing machine that can ask whether the word it has written belongs to a set.</summary>
public interface IOracleMachine : ITuringMachine
{
    /// <summary>Says whether the machine asks in a state, instead of reading a symbol.</summary>
    /// <param name="state">The state.</param>
    /// <returns>True when it asks. The word asked about goes from the head to the next blank.</returns>
    bool IsAsking(int state);

    /// <summary>The state after an answer. Tape and head stay as they are.</summary>
    /// <param name="state">The state the machine asked in.</param>
    /// <param name="answer">Whether the word belongs to the set.</param>
    /// <returns>The next state.</returns>
    int AfterAnswer(int state, bool answer);
}
