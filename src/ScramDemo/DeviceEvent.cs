namespace ScramDemo;

public enum EventPath
{
    CELL,
    RELAY
}

public sealed record DeviceEvent(
    int Row,
    string Device,
    int Seq,
    TimeOnly DeviceTime,
    EventPath Path,
    TimeOnly Arrival,
    int Battery);

public sealed record CorrectedEvent(DeviceEvent Event, TimeSpan Offset, TimeOnly Corrected);

public sealed record BackfillRequest(string Device, int Seq);

public sealed record MissedCheckIn(string Device, int PreviousSeq, int NextSeq, TimeOnly PreviousCorrected, TimeOnly NextCorrected, TimeOnly RaisedAt);
