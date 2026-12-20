namespace ScramDemo;

/// <summary>
/// Creates a list of needed backfills for missing sequences from our de-duplicated events
/// </summary>
public static class BackfillDetector
{
    // Pretty straight-forward, groups by ID, gets the expected sequence range of de-duped events, iterates and notes any missing sequences. 
    public static IReadOnlyList<BackfillRequest> Find(IEnumerable<DeviceEvent> events) =>
        events
            .GroupBy(deviceEvent => deviceEvent.Device)
            .OrderBy(deviceGroup => deviceGroup.Key, StringComparer.Ordinal)
            .SelectMany(deviceGroup =>
            {
                var groupSequences = deviceGroup.Select(deviceEvent => deviceEvent.Seq).ToHashSet();
                return Enumerable.Range(groupSequences.Min(), groupSequences.Max() - groupSequences.Min() + 1)
                    .Where(sequenceCandidate => !groupSequences.Contains(sequenceCandidate))
                    .Select(sequenceCandidate => new BackfillRequest(deviceGroup.Key, sequenceCandidate));
            })
            .ToList();
}
