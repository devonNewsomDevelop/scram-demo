namespace ScramDemo.Tests;

internal static class TestData
{
    public static DeviceEvent Ev(int row, string device, int seq, string deviceTime, EventPath path, string arrival) =>
        new(row, device, seq, T(deviceTime), path, T(arrival), 50);

    public static DeviceEvent Cell(int row, string device, int seq, string deviceTime, string arrival) =>
        Ev(row, device, seq, deviceTime, EventPath.CELL, arrival);

    public static DeviceEvent Relay(int row, string device, int seq, string deviceTime, string arrival) =>
        Ev(row, device, seq, deviceTime, EventPath.RELAY, arrival);

    public static TimeOnly T(string hhmm) => TimeOnly.ParseExact(hhmm, "HH:mm");

    public static DeviceEvent Seq(string device, int seq, string time) =>
        Cell(seq, device, seq, time, time);

    public static CorrectedEvent Corrected(string device, int seq, string time) =>
        new(Seq(device, seq, time), TimeSpan.Zero, T(time));
}
