using static ScramDemo.Tests.TestData;

namespace ScramDemo.Tests;

public class ClockCorrectorTests
{
    private static CorrectedEvent For(IReadOnlyList<CorrectedEvent> result, int seq) =>
        result.Single(correctedEvent => correctedEvent.Event.Seq == seq);

    [Fact]
    public void A_cell_event_is_corrected_by_its_own_offset()
    {
        var result = ClockCorrector.Apply([Cell(1, "D-1", 1, "08:00", "08:07")]);

        Assert.Equal(TimeSpan.FromMinutes(7), result[0].Offset);
        Assert.Equal(ParseTime("08:07"), result[0].Corrected);
    }

    [Fact]
    public void An_event_with_no_earlier_cell_uses_offset_zero()
    {
        var result = ClockCorrector.Apply([
            Relay(1, "D-1", 1, "07:58", "08:02"),
            Cell(2, "D-1", 2, "08:03", "08:05")]);

        Assert.Equal(TimeSpan.Zero, For(result, 1).Offset);
        Assert.Equal(ParseTime("07:58"), For(result, 1).Corrected);
    }

    [Fact]
    public void A_relay_uses_the_most_recent_cell_by_arrival_not_by_seq()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 10, "08:00", "08:05"),
            Cell(2, "D-1", 2, "08:10", "08:25"),
            Relay(3, "D-1", 5, "08:20", "08:40")]);

        Assert.Equal(TimeSpan.FromMinutes(15), For(result, 5).Offset);
        Assert.Equal(ParseTime("08:35"), For(result, 5).Corrected);
    }

    [Fact]
    public void A_cell_arriving_at_the_same_minute_counts()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "08:00", "08:10"),
            Relay(2, "D-1", 2, "08:05", "08:10")]);

        Assert.Equal(TimeSpan.FromMinutes(10), For(result, 2).Offset);
    }

    [Fact]
    public void A_cell_arriving_later_does_not_count()
    {
        var result = ClockCorrector.Apply([
            Relay(1, "D-1", 1, "08:00", "08:10"),
            Cell(2, "D-1", 2, "08:05", "08:20")]);

        Assert.Equal(TimeSpan.Zero, For(result, 1).Offset);
        Assert.Equal(ParseTime("08:00"), For(result, 1).Corrected);
    }

    [Fact]
    public void Offsets_are_per_device()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "08:00", "08:30"),
            Relay(2, "D-2", 1, "08:00", "08:40")]);

        Assert.Equal(TimeSpan.Zero, result.Single(correctedEvent => correctedEvent.Event.Device == "D-2").Offset);
    }

    [Fact]
    public void A_later_cell_replaces_the_offset_for_events_arriving_after_it()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "08:00", "08:07"),
            Cell(2, "D-1", 2, "08:45", "08:51"),
            Relay(3, "D-1", 3, "08:50", "09:20")]);

        Assert.Equal(TimeSpan.FromMinutes(6), For(result, 3).Offset);
        Assert.Equal(ParseTime("08:56"), For(result, 3).Corrected);
    }

    [Fact]
    public void A_negative_offset_moves_the_time_earlier()
    {
        var result = ClockCorrector.Apply([Cell(1, "D-1", 1, "08:10", "08:05")]);

        Assert.Equal(TimeSpan.FromMinutes(-5), result[0].Offset);
        Assert.Equal(ParseTime("08:05"), result[0].Corrected);
    }

    [Fact]
    public void An_ignored_duplicate_contributes_no_offset()
    {
        var (kept, _) = Deduplicator.Apply([
            Cell(1, "D-1", 1, "08:00", "08:05"),
            Cell(2, "D-1", 2, "08:10", "08:40"),
            Cell(3, "D-1", 2, "08:10", "08:12"),
            Relay(4, "D-1", 3, "08:20", "08:45")]);

        var result = ClockCorrector.Apply(kept);

        Assert.Equal(TimeSpan.FromMinutes(2), For(result, 3).Offset);
    }

    [Fact]
    public void Device_time_before_midnight_and_arrival_after_gives_a_positive_offset()
    {
        var result = ClockCorrector.Apply([Cell(1, "D-1", 1, "23:58", "00:03")]);

        Assert.Equal(TimeSpan.FromMinutes(5), result[0].Offset);
        Assert.Equal(ParseTime("00:03"), result[0].Corrected);
    }

    [Fact]
    public void A_relay_arriving_after_midnight_uses_a_cell_that_arrived_before_it()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "23:50", "23:59"),
            Relay(2, "D-1", 2, "23:55", "00:10")]);

        Assert.Equal(TimeSpan.FromMinutes(9), For(result, 2).Offset);
        Assert.Equal(ParseTime("00:04"), For(result, 2).Corrected);
    }

    [Fact]
    public void Cell_events_arriving_in_the_same_minute_each_use_their_own_offset()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "08:03", "08:10"),
            Cell(2, "D-1", 2, "08:05", "08:10")]);

        Assert.Equal(TimeSpan.FromMinutes(7), For(result, 1).Offset);
        Assert.Equal(TimeSpan.FromMinutes(5), For(result, 2).Offset);
    }

    [Fact]
    public void A_relay_arriving_with_tied_cells_uses_the_highest_seq_offset()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-1", 1, "08:03", "08:10"),
            Cell(2, "D-1", 2, "08:05", "08:10"),
            Relay(3, "D-1", 3, "08:07", "08:10")]);

        Assert.Equal(TimeSpan.FromMinutes(5), For(result, 3).Offset);
        Assert.Equal(ParseTime("08:12"), For(result, 3).Corrected);
    }

    [Fact]
    public void Results_are_ordered_by_device_then_seq()
    {
        var result = ClockCorrector.Apply([
            Cell(1, "D-2", 1, "08:00", "08:00"),
            Cell(2, "D-1", 2, "08:00", "08:00"),
            Cell(3, "D-1", 1, "08:00", "08:00")]);

        Assert.Equal([("D-1", 1), ("D-1", 2), ("D-2", 1)], result.Select(correctedEvent => (correctedEvent.Event.Device, correctedEvent.Event.Seq)));
    }
}
