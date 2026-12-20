namespace ScramDemo;

/// <summary>
/// Monitors device checkins and reports a list of any missing checkins of ordinal sequence
/// times that are greater than the given Limit. 
/// </summary>
public static class CheckInMonitor
{
    private static readonly TimeSpan Limit = TimeSpan.FromMinutes(15);

    /*
    * Groups corrected events by device, orders by device
    * then selects a large list of pairs for that device in ordinal sequence order 
    * from there, diffs the pairs' corrected times against each other and compares to the limit
    * everything above the limit is added to a MissedCheckIn list 
    */
    public static IReadOnlyList<MissedCheckIn> Find(IEnumerable<CorrectedEvent> events) =>
        events
            .GroupBy(correctedEvent => correctedEvent.Event.Device)
            .OrderBy(deviceGroup => deviceGroup.Key, StringComparer.Ordinal)
            .SelectMany(ConsecutivePairs)
            .Where(pair => Clock.Diff(pair.Next.Corrected, pair.Previous.Corrected) > Limit)
            .Select(pair => new MissedCheckIn(
                pair.Previous.Event.Device,
                pair.Previous.Event.Seq,
                pair.Next.Event.Seq,
                pair.Previous.Corrected,
                pair.Next.Corrected,
                pair.Previous.Corrected.Add(Limit)))
            .ToList();

    private static IEnumerable<(CorrectedEvent Previous, CorrectedEvent Next)> ConsecutivePairs(IEnumerable<CorrectedEvent> deviceEvents)
    {
        var inSequence = deviceEvents.OrderBy(correctedEvent => correctedEvent.Event.Seq).ToList();
        // This little snippet creates pairs in a sequence. The skip is so each sequence piece does not pair with itself. 
        // This is a quick way to return ordered pairs by sequence to compare timestamps against, which is what happens after the
        // SelectMany that calls thiss
        return inSequence.Zip(inSequence.Skip(1), (previous, next) => (previous, next));
    }
}
