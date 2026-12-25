namespace DSAExperimentation.LeetCode.Solutions.FindMedianFromDataStream;

// The AddNum/FindMedian contract every strategy above implements. Bespoke to this
// problem: no other LeetCode entry shares this shape, so it stays here rather than
// in the library.
internal interface IMedianFinder
{
    void AddNum(int num);

    double FindMedian();
}
