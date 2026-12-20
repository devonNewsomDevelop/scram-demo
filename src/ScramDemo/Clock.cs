namespace ScramDemo;

public static class Clock
{
    private static readonly TimeSpan Day = TimeSpan.FromHours(24);
    private static readonly TimeSpan HalfDay = TimeSpan.FromHours(12);

    /// <summary>
    ///  Midnight handling since we do not have any solid dates
    /// </summary>
    /// <param name="later">The time that is later in the day</param>
    /// <param name="earlier">The time that is earlier in the day</param>
    /// <returns>The calculated time difference accounting for midnight wrapping</returns>
    public static TimeSpan Diff(TimeOnly later, TimeOnly earlier)
    {
        var timeDiff = later.ToTimeSpan() - earlier.ToTimeSpan();
        if (timeDiff > HalfDay) timeDiff -= Day;
        else if (timeDiff <= -HalfDay) timeDiff += Day;
        return timeDiff;
    }
}
