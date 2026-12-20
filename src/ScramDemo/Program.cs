using System.Text.Json;
using ScramDemo;

//Provide an argument following the project in dotnet run to test with other source files. JSON expected
var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data", "events.json");
try
{
    Console.Write(Report.Render(EventLoader.LoadFile(path)));
    return 0;
}
catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Could not read events from '{path}': {exception.Message}");
    return 1;
}
