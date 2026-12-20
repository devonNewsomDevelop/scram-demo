namespace ScramDemo;

/// <summary>
/// Creates a list of needed backfills for missing sequences from our de-duplicated events
/// </summary>
public static class BackfillDetector
{
    // Pretty straight-forward, groups by ID, gets the expected sequence range of de-duped events, iterates and notes any missing sequences. 
    public static IReadOnlyList<BackfillRequest> Find(IEnumerable<DeviceEvent> events)
    {
        var requests = new List<BackfillRequest>();
        var deviceGroups = events
            .GroupBy(deviceEvent => deviceEvent.Device)
            .OrderBy(deviceGroup => deviceGroup.Key, StringComparer.Ordinal);

        foreach (var deviceGroup in deviceGroups)
        {
            var groupSequences = deviceGroup.Select(deviceEvent => deviceEvent.Seq).Distinct().Order().ToList();
            for (var index = 1; index < groupSequences.Count; index++)
            {
                var previous = groupSequences[index - 1];
                var next = groupSequences[index];
                if ((long)next - previous > 1)
                    //add +1 to previous and subtract -1 to next as they are not included in the missing sequences, they are the range edges
                    requests.Add(new BackfillRequest(deviceGroup.Key, previous + 1, next - 1));
            }
        }

        return requests;
    }
}
