namespace ScramDemo.Tests;

internal static class TestData
{
    public static DeviceEvent CreateEvent(int row, string device, int seq, string deviceTime, EventPath path, string arrival) =>
        new(row, device, seq, ParseTime(deviceTime), path, ParseTime(arrival), 50);

    public static DeviceEvent Cell(int row, string device, int seq, string deviceTime, string arrival) =>
        CreateEvent(row, device, seq, deviceTime, EventPath.CELL, arrival);

    public static DeviceEvent Relay(int row, string device, int seq, string deviceTime, string arrival) =>
        CreateEvent(row, device, seq, deviceTime, EventPath.RELAY, arrival);

    public static TimeOnly ParseTime(string timeText) => TimeOnly.ParseExact(timeText, "HH:mm");

    public static DeviceEvent CellAt(string device, int seq, string time) =>
        Cell(seq, device, seq, time, time);

    public static CorrectedEvent CorrectedAt(string device, int seq, string time) =>
        new(CellAt(device, seq, time), TimeSpan.Zero, ParseTime(time));
}
