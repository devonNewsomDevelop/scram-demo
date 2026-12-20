using static ScramDemo.Tests.TestData;

namespace ScramDemo.Tests;

public class CheckInMonitorTests
{
    [Fact]
    public void A_gap_of_exactly_fifteen_minutes_does_not_alert() =>
        Assert.Empty(CheckInMonitor.Find([CorrectedAt("D-1", 1, "08:00"), CorrectedAt("D-1", 2, "08:15")]));

    [Fact]
    public void A_gap_of_sixteen_minutes_alerts_at_the_earlier_time_plus_fifteen()
    {
        var alerts = CheckInMonitor.Find([CorrectedAt("D-1", 1, "08:00"), CorrectedAt("D-1", 2, "08:16")]);

        var alert = Assert.Single(alerts);
        Assert.Equal(new MissedCheckIn("D-1", 1, 2, ParseTime("08:00"), ParseTime("08:16"), ParseTime("08:15")), alert);
    }

    [Fact]
    public void Events_are_compared_in_sequence_order_not_input_order()
    {
        var alerts = CheckInMonitor.Find([
            CorrectedAt("D-1", 3, "08:40"),
            CorrectedAt("D-1", 1, "08:00"),
            CorrectedAt("D-1", 2, "08:10")]);

        var alert = Assert.Single(alerts);
        Assert.Equal((2, 3), (alert.PreviousSeq, alert.NextSeq));
    }

    [Fact]
    public void A_missing_sequence_number_does_not_itself_raise_an_alert() =>
        Assert.Empty(CheckInMonitor.Find([CorrectedAt("D-1", 1, "08:00"), CorrectedAt("D-1", 5, "08:10")]));

    [Fact]
    public void A_higher_seq_with_an_earlier_corrected_time_does_not_alert() =>
        Assert.Empty(CheckInMonitor.Find([CorrectedAt("D-1", 1, "08:30"), CorrectedAt("D-1", 2, "08:00")]));

    [Fact]
    public void A_single_event_does_not_alert() =>
        Assert.Empty(CheckInMonitor.Find([CorrectedAt("D-1", 1, "08:00")]));

    [Fact]
    public void Gaps_are_found_per_device()
    {
        var alerts = CheckInMonitor.Find([
            CorrectedAt("D-1", 1, "08:00"),
            CorrectedAt("D-2", 1, "08:30"),
            CorrectedAt("D-1", 2, "08:20"),
            CorrectedAt("D-2", 2, "08:50")]);

        Assert.Equal([("D-1", ParseTime("08:15")), ("D-2", ParseTime("08:45"))], alerts.Select(alert => (alert.Device, alert.RaisedAt)));
    }

    [Fact]
    public void Each_consecutive_pair_is_checked()
    {
        var alerts = CheckInMonitor.Find([
            CorrectedAt("D-1", 1, "08:00"),
            CorrectedAt("D-1", 2, "08:20"),
            CorrectedAt("D-1", 3, "08:50")]);

        Assert.Equal([ParseTime("08:15"), ParseTime("08:35")], alerts.Select(alert => alert.RaisedAt));
    }

    [Fact]
    public void A_gap_across_midnight_alerts_when_over_fifteen_minutes()
    {
        var alerts = CheckInMonitor.Find([CorrectedAt("D-1", 1, "23:50"), CorrectedAt("D-1", 2, "00:10")]);

        var alert = Assert.Single(alerts);
        Assert.Equal(ParseTime("00:05"), alert.RaisedAt);
    }

    [Fact]
    public void A_gap_across_midnight_of_fifteen_minutes_does_not_alert() =>
        Assert.Empty(CheckInMonitor.Find([CorrectedAt("D-1", 1, "23:50"), CorrectedAt("D-1", 2, "00:05")]));
}
