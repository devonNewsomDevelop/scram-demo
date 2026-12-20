namespace ScramDemo;

/// <summary>
/// Corrects device time following a specific guideline for CELL and RELAY paths
/// CELL: Uses its own offset for itself. In the case of two CELL events on the same minute, the later sequence is used for the next RELAY.
/// RELAY: Uses the latest CELL event offset to correct its device time, latest in terms of Arrival
/// </summary>
public static class ClockCorrector
{
    public static IReadOnlyList<CorrectedEvent> Apply(IEnumerable<DeviceEvent> events)
    {
        var eventList = events.ToList();
        var cellsByDevice = eventList
            .Where(deviceEvent => deviceEvent.Path == EventPath.CELL)
            .ToLookup(deviceEvent => deviceEvent.Device);

        return eventList
            .Select(deviceEvent => Correct(deviceEvent, cellsByDevice[deviceEvent.Device]))
            .OrderBy(correctedEvent => correctedEvent.Event.Device, StringComparer.Ordinal)
            .ThenBy(correctedEvent => correctedEvent.Event.Seq)
            .ToList();
    }

    private static CorrectedEvent Correct(DeviceEvent deviceEvent, IEnumerable<DeviceEvent> deviceCells)
    {
        // The reading of "CELL event for that device that arrived AT or before this event arrived"
        // led me to choose to go with the cell's own offset for its own clock correction
        var offset = deviceEvent.Path == EventPath.CELL
            // CELL events offset for themselves
            ? Clock.Diff(deviceEvent.Arrival, deviceEvent.DeviceTime)
            // Other events (RELAY) use the most recent CELL arrival as its offset
            : deviceCells
            .Select(deviceCell => (Cell: deviceCell, Age: Clock.Diff(deviceEvent.Arrival, deviceCell.Arrival)))
            .Where(deviceCellWithAge => deviceCellWithAge.Age >= TimeSpan.Zero)
            .OrderBy(deviceCellWithAge => deviceCellWithAge.Age)
            .ThenByDescending(deviceCellWithAge => deviceCellWithAge.Cell.Seq)
            .Select(deviceCellWithAge => Clock.Diff(deviceCellWithAge.Cell.Arrival, deviceCellWithAge.Cell.DeviceTime))
            .FirstOrDefault();

        return new CorrectedEvent(deviceEvent, offset, deviceEvent.DeviceTime.Add(offset));
    }
}
