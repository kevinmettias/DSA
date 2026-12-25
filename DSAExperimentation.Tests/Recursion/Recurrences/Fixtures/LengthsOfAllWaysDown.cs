using DSAExperimentation.Recursion.Recurrences;

namespace DSAExperimentation.Tests.Recursion.Recurrences.Fixtures;

// Adds up the lengths of all ways from a vertex down to a leaf. The length so far is handed down, so the value of a vertex
// depends on how far the way has come already, and not on the vertex alone.
internal sealed class LengthsOfAllWaysDown(int[][] children) : IRecurrence<(int Vertex, int Length), int>
{
    public int Replay((int Vertex, int Length) state, IRecurrence<(int Vertex, int Length), int> rest) =>
        children[state.Vertex].Length == 0
            ? state.Length
            : children[state.Vertex].Sum(child => rest.Replay((child, state.Length + 1), rest));
}
