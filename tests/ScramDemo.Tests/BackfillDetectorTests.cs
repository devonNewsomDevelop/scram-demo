using static ScramDemo.Tests.TestData;

namespace ScramDemo.Tests;

public class BackfillDetectorTests
{
    private static IEnumerable<DeviceEvent> Events(string device, params int[] seqs) =>
        seqs.Select(seq => CellAt(device, seq, "08:00"));

    [Fact]
    public void Contiguous_sequence_numbers_need_no_backfill() =>
        Assert.Empty(BackfillDetector.Find(Events("D-1", 1, 2, 3)));

    [Fact]
    public void A_single_event_needs_no_backfill() =>
        Assert.Empty(BackfillDetector.Find(Events("D-1", 7)));

    [Fact]
    public void Reports_every_missing_number_between_lowest_and_highest() =>
        Assert.Equal(
            [new BackfillRequest("D-1", 3, 3), new BackfillRequest("D-1", 5, 6)],
            BackfillDetector.Find(Events("D-1", 1, 2, 4, 7)));

    [Fact]
    public void Numbers_outside_the_range_are_not_reported() =>
        Assert.DoesNotContain(BackfillDetector.Find(Events("D-1", 5, 7)), backfillRequest => backfillRequest.FirstMissing < 5 || backfillRequest.LastMissing > 7);

    [Fact]
    public void Input_order_does_not_matter() =>
        Assert.Equal(
            [new BackfillRequest("D-1", 2, 2)],
            BackfillDetector.Find(Events("D-1", 3, 1)));

    [Fact]
    public void Gaps_are_found_per_device() =>
        Assert.Equal(
            [new BackfillRequest("D-1", 2, 2)],
            BackfillDetector.Find(Events("D-1", 1, 3).Concat(Events("D-2", 200, 201))));

    [Fact]
    public void The_same_seq_on_another_device_does_not_fill_a_gap() =>
        Assert.Equal(
            [new BackfillRequest("D-1", 2, 2)],
            BackfillDetector.Find(Events("D-1", 1, 3).Concat(Events("D-2", 2))));

    [Fact]
    public void The_widest_possible_gap_is_one_request_without_overflow() =>
        Assert.Equal(
            [new BackfillRequest("D-1", int.MinValue + 1, int.MaxValue - 1)],
            BackfillDetector.Find(Events("D-1", int.MinValue, int.MaxValue)));
}
