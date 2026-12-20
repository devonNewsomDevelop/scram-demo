namespace ScramDemo;

/// <summary>
/// Handles de-depulication of events, returns tuple of non-duplicates and excluded duplicates
/// </summary>
public static class Deduplicator
{
    public static (IReadOnlyList<DeviceEvent> Kept, IReadOnlyList<DeviceEvent> Ignored) Apply(IEnumerable<DeviceEvent> events)
    {
        var kept = new List<DeviceEvent>();
        var ignored = new List<DeviceEvent>();

        // Grouping by ID and sequence then determining the original copy based on which arrived earliest of the group
        foreach (var group in events.GroupBy(deviceEvent => (deviceEvent.Device, deviceEvent.Seq)))
        {
            var winner = group.Aggregate(Earlier);
            kept.Add(winner);
            ignored.AddRange(group.Where(deviceEvent => deviceEvent != winner));
        }

        return (kept.OrderBy(deviceEvent => deviceEvent.Row).ToList(), ignored.OrderBy(deviceEvent => deviceEvent.Row).ToList());
    }

    private static DeviceEvent Earlier(DeviceEvent currentBest, DeviceEvent candidate)
    {
        var diff = Clock.Diff(candidate.Arrival, currentBest.Arrival);
        // In the rare instance that even the time is identical, we will use row number as the tiebreaker. 
        return diff < TimeSpan.Zero || (diff == TimeSpan.Zero && candidate.Row < currentBest.Row) ? candidate : currentBest;
    }
}
