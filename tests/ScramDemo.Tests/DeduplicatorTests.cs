using static ScramDemo.Tests.TestData;

namespace ScramDemo.Tests;

public class DeduplicatorTests
{
    [Fact]
    public void Keeps_the_copy_that_arrived_first_and_ignores_the_later_one()
    {
        var late = Relay(1, "D-1", 5, "08:00", "08:30");
        var early = Cell(2, "D-1", 5, "08:00", "08:05");

        var (kept, ignored) = Deduplicator.Apply([late, early]);

        Assert.Equal([early], kept);
        Assert.Equal([late], ignored);
    }

    [Fact]
    public void Keeps_the_earliest_of_three_copies()
    {
        var a = Relay(1, "D-1", 5, "08:00", "08:30");
        var b = Relay(2, "D-1", 5, "08:00", "08:20");
        var c = Cell(3, "D-1", 5, "08:00", "08:10");

        var (kept, ignored) = Deduplicator.Apply([a, b, c]);

        Assert.Equal([c], kept);
        Assert.Equal([a, b], ignored);
    }

    [Fact]
    public void A_tied_arrival_keeps_the_lower_row()
    {
        var first = Cell(1, "D-1", 5, "08:00", "08:10");
        var second = Relay(2, "D-1", 5, "08:00", "08:10");

        var (kept, ignored) = Deduplicator.Apply([second, first]);

        Assert.Equal([first], kept);
        Assert.Equal([second], ignored);
    }

    [Fact]
    public void The_same_seq_on_different_devices_is_not_a_duplicate()
    {
        var a = Cell(1, "D-1", 5, "08:00", "08:05");
        var b = Cell(2, "D-2", 5, "08:00", "08:05");

        var (kept, ignored) = Deduplicator.Apply([a, b]);

        Assert.Equal([a, b], kept);
        Assert.Empty(ignored);
    }

    [Fact]
    public void Events_without_copies_are_all_kept_in_row_order()
    {
        var a = Cell(2, "D-1", 6, "08:05", "08:06");
        var b = Cell(1, "D-1", 5, "08:00", "08:01");

        var (kept, ignored) = Deduplicator.Apply([a, b]);

        Assert.Equal([b, a], kept);
        Assert.Empty(ignored);
    }

    [Fact]
    public void Arrival_across_midnight_counts_as_later()
    {
        var beforeMidnight = Cell(1, "D-1", 5, "23:50", "23:58");
        var afterMidnight = Relay(2, "D-1", 5, "23:50", "00:03");

        var (kept, ignored) = Deduplicator.Apply([afterMidnight, beforeMidnight]);

        Assert.Equal([beforeMidnight], kept);
        Assert.Equal([afterMidnight], ignored);
    }
}
