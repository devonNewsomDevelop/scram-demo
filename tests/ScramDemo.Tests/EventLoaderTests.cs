using System.Text.Json;

namespace ScramDemo.Tests;

public class EventLoaderTests
{
    private const string Valid = """
        [{ "row": 1, "device": "D-1", "seq": 5, "deviceTime": "08:00", "path": "CELL", "arrival": "08:07", "battery": 70 }]
        """;

    [Fact]
    public void Parses_a_valid_event()
    {
        var e = Assert.Single(EventLoader.Parse(Valid));

        Assert.Equal(new DeviceEvent(1, "D-1", 5, TestData.ParseTime("08:00"), EventPath.CELL, TestData.ParseTime("08:07"), 70), e);
    }

    [Fact]
    public void Rejects_an_unknown_path() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse(Valid.Replace("CELL", "WIFI")));

    [Fact]
    public void Rejects_a_missing_field() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse(Valid.Replace("\"seq\": 5, ", "")));

    [Fact]
    public void Rejects_a_time_that_is_not_hh_mm() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse(Valid.Replace("08:07", "8am")));

    [Fact]
    public void Loads_the_bundled_data_file() =>
        Assert.Equal(16, EventLoader.LoadFile(Path.Combine(AppContext.BaseDirectory, "data", "events.json")).Count);

    [Fact]
    public void Rejects_a_null_device() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse(Valid.Replace("\"D-1\"", "null")));

    [Fact]
    public void Rejects_an_empty_device() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse(Valid.Replace("\"D-1\"", "\"  \"")));

    [Fact]
    public void Rejects_a_null_entry() =>
        Assert.Throws<JsonException>(() => EventLoader.Parse("[null]"));
}
