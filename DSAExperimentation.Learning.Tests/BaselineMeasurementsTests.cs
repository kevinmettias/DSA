using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Tests;

// The benchmark tier's baseline table as the index reads it (P1.2): the captured date and the arms
// measured, each named by its class and method however many parameter sets the table holds for it.
public sealed partial class BaselineMeasurementsTests
{
    [Fact]
    public void Read_KeepsTheCapturedDateTheMeasuredArmsAndTheSourceDate()
    {
        var path = ProbeTableOf(
            "# captured 2026-10-03\n"
            + "# columns\tname\tmeanNanoseconds\n"
            + "A.B.Class.Tree(NodeCount: 10)\t1.5\t2\n"
            + "A.B.Class.Tree(NodeCount: 20)\t2.5\t3\n"
            + "A.B.Class.Dag(NodeCount: 10)\t4.0\t4\n");

        try
        {
            var measurements = BaselineMeasurements.Read(path);

            Assert.Equal(new DateOnly(2026, 10, 3), measurements.Captured);
            Assert.Equal(["A.B.Class.Dag", "A.B.Class.Tree"], measurements.ArmIdentities.Order(StringComparer.Ordinal));
            Assert.Equal("baseline.tsv (2026-10-03)", measurements.Source);
            Assert.Equal(
                [
                    new BaselineMeasurementRow("A.B.Class.Tree", "NodeCount: 10", 1.5, 2),
                    new BaselineMeasurementRow("A.B.Class.Tree", "NodeCount: 20", 2.5, 3),
                    new BaselineMeasurementRow("A.B.Class.Dag", "NodeCount: 10", 4.0, 4),
                ],
                measurements.Rows);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Read_KeepsTheConditionsOfTheCommentHeader()
    {
        var path = ProbeTableOf(
            "# host\tDesktop | .NET 10\n"
            + "# job\t(IterationCount=15)\n"
            + "# captured\t2026-10-03\n"
            + "# columns\tname\tmeanNanoseconds\tallocatedBytes\n"
            + "A.B.Class.Tree\t1.5\t2\n");

        try
        {
            var measurements = BaselineMeasurements.Read(path);

            Assert.Equal("Desktop | .NET 10", measurements.Conditions["host"]);
            Assert.Equal("(IterationCount=15)", measurements.Conditions["job"]);
            Assert.Equal("name\tmeanNanoseconds\tallocatedBytes", measurements.Conditions["columns"]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Read_WithoutACapturedDate_IsRefused()
    {
        var path = ProbeTableOf("# columns\tname\n");

        try
        {
            Assert.Throws<InvalidOperationException>(() => BaselineMeasurements.Read(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string ProbeTableOf(string text)
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"baseline-probe-{Guid.NewGuid():N}.tsv");
        File.WriteAllText(path, text);

        return path;
    }
}
