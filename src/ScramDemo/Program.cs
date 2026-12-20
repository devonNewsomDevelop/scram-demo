using ScramDemo;

//Provide an argument following the project in dotnet run to test with other source files. JSON expected
var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data", "events.json");
Console.Write(Report.Render(EventLoader.LoadFile(path)));
