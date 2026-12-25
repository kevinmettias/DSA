namespace DSAExperimentation.LeetCode.Solutions.KthLargestElementInAStream;

// The Add contract every strategy above implements. Bespoke to this problem: no
// other LeetCode entry shares this shape, so it stays here rather than in
// the library.
internal interface IKthLargestStream
{
    int Add(int val);
}
