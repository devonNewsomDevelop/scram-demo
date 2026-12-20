namespace ScramDemo.Tests;

public class ClockTests
{
    [Theory]
    [InlineData("08:00", "08:00", 0)]
    [InlineData("08:20", "08:05", 15)]
    [InlineData("08:05", "08:20", -15)]
    [InlineData("00:05", "23:55", 10)]
    [InlineData("23:55", "00:05", -10)]
    [InlineData("12:00", "00:00", 720)]
    [InlineData("00:00", "12:00", 720)]
    public void Diff_returns_signed_minutes_the_shorter_way_around(string later, string earlier, int minutes) =>
        Assert.Equal(TimeSpan.FromMinutes(minutes), Clock.Diff(TestData.ParseTime(later), TestData.ParseTime(earlier)));
}
