using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScramDemo;

/// <summary>
/// Parses JSON data into DeviceEvents from a given JSON file.
/// </summary>
public static class EventLoader
{
    public static IReadOnlyList<DeviceEvent> LoadFile(string path) => Parse(File.ReadAllText(path));

    public static IReadOnlyList<DeviceEvent> Parse(string json)
    {
        var events = JsonSerializer.Deserialize<List<DeviceEvent>>(json, CreateOptions())
            ?? throw new JsonException("Event file is empty.");

        if (events.Any(deviceEvent => deviceEvent is null))
            throw new JsonException("The event list contains a null entry.");

        var blankDevice = events.FirstOrDefault(deviceEvent => string.IsNullOrWhiteSpace(deviceEvent.Device));
        if (blankDevice is not null)
            throw new JsonException($"Row {blankDevice.Row} has an empty device.");

        return events;
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            RespectRequiredConstructorParameters = true,
            RespectNullableAnnotations = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };
        // Allows for CELL and RELAY enums
        options.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        options.Converters.Add(new TimeOnlyConverter());
        return options;
    }

    /* 
    * This class is to describe the time conversion rules for the JSON parsing.
    * We are not allowing time in the form of 8AM or whatever other format, just HH:mm 
    */
    private sealed class TimeOnlyConverter : JsonConverter<TimeOnly>
    {
        private const string Format = "HH:mm";

        public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var text = reader.GetString();
            if (text is null || !TimeOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
                throw new JsonException($"Expected a time as {Format}, got '{text}'.");
            return value;
        }

        public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
