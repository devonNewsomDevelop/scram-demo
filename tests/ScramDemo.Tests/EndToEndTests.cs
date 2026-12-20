namespace ScramDemo.Tests;

/// <summary>
/// This test is not something I would typically allow AI to add, at least not this way. 
/// Feels too hard-coded, any adjustments to the report format would fail this test. 
/// You may be wondering why I am leaving it here - I want to prove I am reading my tests!
/// </summary>
public class EndToEndTests
{
  private const string Expected = """
        DUPLICATES IGNORED
          row 3: D-7 seq 103 RELAY arrived 08:45
          row 15: D-9 seq 205 RELAY arrived 08:40

        CORRECTED TIMES
          D-7 seq 101 CELL  device 08:00 arrived 08:07 offset +7 corrected 08:07
          D-7 seq 102 CELL  device 08:05 arrived 08:12 offset +7 corrected 08:12
          D-7 seq 103 CELL  device 08:10 arrived 08:17 offset +7 corrected 08:17
          D-7 seq 104 RELAY device 08:15 arrived 08:45 offset +7 corrected 08:22
          D-7 seq 106 CELL  device 08:25 arrived 08:32 offset +7 corrected 08:32
          D-7 seq 107 CELL  device 08:45 arrived 08:51 offset +6 corrected 08:51
          D-7 seq 108 RELAY device 08:50 arrived 09:20 offset +6 corrected 08:56
          D-7 seq 112 CELL  device 09:10 arrived 09:16 offset +6 corrected 09:16
          D-9 seq 201 RELAY device 07:58 arrived 08:02 offset 0 corrected 07:58
          D-9 seq 202 CELL  device 08:03 arrived 08:05 offset +2 corrected 08:05
          D-9 seq 203 CELL  device 08:08 arrived 08:10 offset +2 corrected 08:10
          D-9 seq 204 RELAY device 08:30 arrived 08:40 offset +2 corrected 08:32
          D-9 seq 205 CELL  device 08:35 arrived 08:37 offset +2 corrected 08:37
          D-9 seq 206 CELL  device 08:40 arrived 08:42 offset +2 corrected 08:42

        BACKFILL REQUESTS
          D-7: 105, 109, 110, 111
          D-9: none

        MISSED CHECK-IN ALERTS
          D-7 at 08:47: seq 106 (08:32) to seq 107 (08:51)
          D-7 at 09:11: seq 108 (08:56) to seq 112 (09:16)
          D-9 at 08:25: seq 203 (08:10) to seq 204 (08:32)

        """;

  [Fact]
  public void The_provided_data_produces_the_expected_report()
  {
    var events = EventLoader.LoadFile(Path.Combine(AppContext.BaseDirectory, "data", "events.json"));

    Assert.Equal(Expected.ReplaceLineEndings("\n"), Report.Render(events));
  }
}
