namespace DSAExperimentation.LeetCode.Solutions.RLEIterator;

// The next(elementCount) contract every strategy above implements. Bespoke to this
// problem: no other LeetCode entry shares this shape, so it stays here rather than
// in the library.
internal interface IRleIterator
{
    int Next(int elementCount);
}
