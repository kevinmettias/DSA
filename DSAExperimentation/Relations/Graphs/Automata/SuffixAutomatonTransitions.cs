using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Relations.Graphs.Automata;

// The suffix automaton's answer to the shared labeled-transition lookup (round 8, H4): a state is its
// index in the automaton's state list, and a label's target is read from that state's transition map.
// Internal with the state class it reads; the automaton's substring walk goes through it by LabeledWalk.
[Represents(typeof(SuffixAutomaton), "labeled transition system")]
internal readonly struct SuffixAutomatonTransitions(List<SuffixAutomatonState> states) : ILabeledTransitionLookup<int, char>
{
    public bool TryTargetFrom(int state, char label, out int target) => states[state].Transitions.TryGetValue(label, out target);
}
