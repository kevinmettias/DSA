using DSAExperimentation.LeetCode.Catalog.Sync;
using DSAExperimentation.LeetCode.Catalog.Sync.Dataset;

namespace DSAExperimentation.LeetCode.Catalog.Sync.Tests;

public sealed partial class DatasetCommandTests
{
    [Fact]
    public void FormatReportRow_FieldsWithNewlinesTabsAndBackslashes_StayOnOneLine()
    {
        var dropped = new DroppedCase(
            "fixture", DatasetDropReason.NamesDiffer, "a = \"x\ny\tz\\\"", "1\r\n2");

        var row = DatasetCommand.FormatReportRow(dropped);

        Assert.Equal("NamesDiffer\tfixture\ta = \"x\\ny\\tz\\\\\"\t1\\r\\n2", row);
        Assert.Equal(4, row.Split('\t').Length);
    }
}
