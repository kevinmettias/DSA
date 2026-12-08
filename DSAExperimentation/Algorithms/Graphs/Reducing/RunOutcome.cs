namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// How a run under bounded execution ended (C2), beside the state it ended with: completed, or stopped
// because a stack the caller bounded was full. Which stack is the point - an algorithm with an execution
// stack and a stack of its own (Tarjan's frames and its component stack) reports which ran out, since the
// caller sizes them apart.
/// <summary>How a bounded run ended.</summary>
public enum RunOutcome
{
    /// <summary>The run finished, or its algebra stopped it early; nothing ran out.</summary>
    Completed = 0,

    /// <summary>A node needed an execution frame past the frame stack's capacity.</summary>
    FramesExhausted = 1,

    /// <summary>The algorithm's own stack, apart from its frames, was full.</summary>
    WorkStackExhausted = 2,
}
