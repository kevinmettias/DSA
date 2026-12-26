namespace DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

// The longest way down from a node along which neighbours differ, in nodes. It carries the label it begins with, because
// only the node above can tell whether the edge to it may be used.
internal readonly record struct Arm(int Length, char Label);
