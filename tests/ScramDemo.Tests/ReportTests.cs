using static ScramDemo.Tests.TestData;

namespace ScramDemo.Tests;

public class ReportTests
{
    [Fact]
    public void Gaps_of_up_to_ten_are_listed_and_larger_gaps_are_summarised()
    {
        var report = Report.Render([
            CellAt("D-1", 1, "08:00"),
            CellAt("D-1", 12, "08:05"),
            CellAt("D-2", 1, "08:00"),
            CellAt("D-2", 13, "08:05")]);

        Assert.Contains("  D-1: 2, 3, 4, 5, 6, 7, 8, 9, 10, 11\n", report);
        Assert.Contains("  D-2: 2 to 12 (11 missing)\n", report);
    }
}
