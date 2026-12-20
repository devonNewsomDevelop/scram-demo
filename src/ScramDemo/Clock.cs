namespace ScramDemo;

public static class Clock
{
    private static readonly TimeSpan Day = TimeSpan.FromHours(24);
    private static readonly TimeSpan HalfDay = TimeSpan.FromHours(12);

    public static TimeSpan Diff(TimeOnly later, TimeOnly earlier)
    {
        var d = later.ToTimeSpan() - earlier.ToTimeSpan();
        if (d > HalfDay) d -= Day;
        else if (d <= -HalfDay) d += Day;
        return d;
    }
}
