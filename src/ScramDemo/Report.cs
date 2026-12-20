using System.Text;

namespace ScramDemo;

/// <summary>
/// Main reporter class that takes in event data and runs that data through the <see cref="Deduplicator"/>, <see cref="ClockCorrector"/>, <see cref="BackfillDetector"/>, and <see cref="CheckInMonitor"/>
/// before printing out alert report to console 
/// </summary>
public static class Report
{
    private const int MaxListedGap = 10;

    public static string Render(IReadOnlyList<DeviceEvent> events)
    {
        var (kept, ignored) = Deduplicator.Apply(events);
        var corrected = ClockCorrector.Apply(kept);
        var backfill = BackfillDetector.Find(kept);
        var alerts = CheckInMonitor.Find(corrected);

        var report = new StringBuilder();

        Line("DUPLICATES IGNORED");
        if (ignored.Count == 0)
            Line("  none");
        foreach (var deviceEvent in ignored)
            Line($"  row {deviceEvent.Row}: {deviceEvent.Device} seq {deviceEvent.Seq} {deviceEvent.Path} arrived {Time(deviceEvent.Arrival)}");

        Line();
        Line("CORRECTED TIMES");
        foreach (var correctedEvent in corrected)
        {
            var deviceEvent = correctedEvent.Event;
            Line($"  {deviceEvent.Device} seq {deviceEvent.Seq} {deviceEvent.Path,-5}" +
                 $" device {Time(deviceEvent.DeviceTime)} arrived {Time(deviceEvent.Arrival)}" +
                 $" offset {Minutes(correctedEvent.Offset)} corrected {Time(correctedEvent.Corrected)}");
        }

        Line();
        Line("BACKFILL REQUESTS");
        var devices = kept.Select(deviceEvent => deviceEvent.Device).Distinct().OrderBy(device => device, StringComparer.Ordinal);
        foreach (var device in devices)
        {
            var gaps = backfill.Where(backfillRequest => backfillRequest.Device == device).Select(Describe).ToList();
            Line($"  {device}: {(gaps.Count == 0 ? "none" : string.Join(", ", gaps))}");
        }

        Line();
        Line("MISSED CHECK-IN ALERTS");
        if (alerts.Count == 0)
            Line("  none");
        foreach (var alert in alerts)
            Line($"  {alert.Device} at {Time(alert.RaisedAt)}:" +
                 $" seq {alert.PreviousSeq} ({Time(alert.PreviousCorrected)})" +
                 $" to seq {alert.NextSeq} ({Time(alert.NextCorrected)})");

        return report.ToString();

        void Line(string text = "") => report.Append(text).Append('\n');
    }

    private static string Describe(BackfillRequest backfillRequest) =>
        backfillRequest.MissingCount <= MaxListedGap
            ? string.Join(", ", Enumerable.Range(backfillRequest.FirstMissing, (int)backfillRequest.MissingCount))
            : $"{backfillRequest.FirstMissing} to {backfillRequest.LastMissing} ({backfillRequest.MissingCount} missing)";

    private static string Time(TimeOnly t) => t.ToString("HH:mm");

    // To show offsets more clearly
    private static string Minutes(TimeSpan t) => ((int)t.TotalMinutes).ToString("+0;-0;0");
}
