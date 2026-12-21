# SCRAM Demo

This is a .NET console app that applies the duplicate, clock-correction, backfill and missed-check-in rules to device events and then prints a report.
I am writing this as the developer, Devon, and this demo was code assisted by Claude Code (I am literally writing this, to be clear). All comments are also hand-written by me, and some of the code has been modified by hand as well. 

## Installation and running

The only dependency is the **.NET 10 SDK**. Git is optional: use it to clone, or download the repository as a ZIP from GitHub and extract it.

### Windows

1. Install the .NET 10 SDK, in PowerShell:
   ```powershell
   winget install Microsoft.DotNet.SDK.10
   ```
   Or download the installer from https://dotnet.microsoft.com/download/dotnet/10.0.
2. Open a **new** terminal, then check: `dotnet --version` should print `10.x`.
3. Get the code:
   ```powershell
   git clone https://github.com/devonNewsomDevelop/scram-demo.git
   cd scram-demo
   ```
4. Run the report: `dotnet run --project src/ScramDemo`
5. Run the tests: `dotnet test`

### macOS

1. Install the .NET 10 SDK, using Homebrew:
   ```bash
   brew install --cask dotnet-sdk
   ```
   Or download the installer (Apple Silicon: Arm64, Intel: x64) from https://dotnet.microsoft.com/download/dotnet/10.0.
2. Open a **new** terminal, then check: `dotnet --version` should print `10.x`.
3. Get the code:
   ```bash
   git clone https://github.com/devonNewsomDevelop/scram-demo.git
   cd scram-demo
   ```
4. Run the report: `dotnet run --project src/ScramDemo`
5. Run the tests: `dotnet test`

### Linux

1. Install the .NET 10 SDK with Microsoft's install script (works on any distribution):
   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 10.0
   export DOTNET_ROOT="$HOME/.dotnet"
   export PATH="$PATH:$DOTNET_ROOT"
   ```
   Add the two `export` lines to `~/.bashrc` (or your shell's profile) to keep them.
   If `dotnet` fails with an ICU error, install the ICU library: `sudo apt-get install -y libicu-dev` (Debian/Ubuntu) or `sudo dnf install -y libicu` (Fedora/RHEL).
2. Check: `dotnet --version` should print `10.x`.
3. Get the code:
   ```bash
   git clone https://github.com/devonNewsomDevelop/scram-demo.git
   cd scram-demo
   ```
4. Run the report: `dotnet run --project src/ScramDemo`
5. Run the tests: `dotnet test`

### Using a different data file

The report reads `src/ScramDemo/data/events.json` by default. To use another file with the same format:

```
dotnet run --project src/ScramDemo -- path/to/example.json
```

## Running the tests

From the repository root, on any OS:

```
dotnet test
```

The suite is in `tests/ScramDemo.Tests`: one test class per rule, plus tests for the clock helper, the JSON loader, and an end-to-end test that checks the full report for the challenge data.

To run one class, for example the clock-correction tests:

```
dotnet test --filter FullyQualifiedName~ClockCorrectorTests
```

To list each test by name as it runs:

```
dotnet test --logger "console;verbosity=detailed"
```

## Assumptions

- **Input:** events are a JSON array with `row`, `device`, `seq`, `deviceTime`, `path`, `arrival` and `battery`. Times are `HH:mm`, and `path` is `CELL` or `RELAY`. A missing field, an unknown path or a badly formatted time stops the run with an error.
- **Duplicates:** If two copies arrive in the same minute, the lower row is kept.
- **CELL events** are corrected by their own offset, since "at or before this event arrived" includes the event itself.
- **Other events** use the most recent CELL by arrival time. If several CELL events arrived in the same minute, the one with the highest sequence number is used. With no earlier CELL, the offset is 0.
- **Midnight:** times have no date, so each time difference is read the shorter way around the clock (23:55 to 00:05 is +10 minutes). This assumes no two related times are more than 12 hours apart, because otherwise this will be impossible to determine. 
- **Backfill** reports only numbers missing between a device's lowest and highest sequence number. Nothing before the lowest or after the highest is requested. For example, our sequences are 100 -> onward and 200 -> onward, meaning we wouldn't want to detect a missing sequence for anything below 100 / 200. 
- **Missed check-in:** "more than 15 minutes" is strict, so a gap of exactly 15 minutes does not alert. A negative gap (a higher sequence number with an earlier corrected time) does not alert. This isn't in the test data but Claude caught it as an edge case, so throwing this in here just to be clear. 
- **Missed check-in pt 2:** "Missed check-in:using corrected times in sequence order" this accounts for a missing sequence. If we have SEQ 3 and SEQ 5 with no SEQ 4, SEQ 3 and 5 are paired and compared instead. 

## Time spent
Total time spent actually developing the code is around 90 minutes total. Editing another 30. Most of time was spent creating the design for Claude Code and then correcting issues with it after.

## Scalability
This is a very small, quick process that would easily churn through hundreds of thousands of devices without issue. This could easily be used in a service bus as a message consumer or some sort of event hub. Partition amount would need to be decided by load testing, but it wouldn't take very many.

Each partition could handle a set of devices that always hash to that partion. Again, you'd want to start small first and see how it goes with load testing. If you have a much larger production set than reasonably testable, you'd want to overshoot for the intiial testing and scale back.

## Late events

Most of the handling for late events are already handled due to the nature of this program since sequencing and timing data will remain regardless of when the event arrives. The only exception is that late events may cause a false check-in alert if it was late enough. This would need to be something accounted for with further design in a real setting. Anything very late would be dead-lettered for historical auditing purposes and in the context of this company this would be very important. 

## Restarting
A consumer should only fully commit the partion after it finalizes the state and output. This way replaying is harmless since anything new would be seen as a duplicate. 

## Monitoring
These events would be easy to monitor with the current system. Measuring throughput and latency would be trivial.

## LLM-baed feature that could help operators with this data
This type of data could easily be analyzed by an LLM to quickly summarize mass reports of information and, if metrics were added as mentioned in monitoring and scalability, this too would not be hard to achieve. You would want to first run this yourself to form a context for the LLM to understand what is useful and what isn't, but overall the LLM would likely find the data easy to work with. 

## Suggestion or rejection
The entire way Claude Code tried to approach writing the report made my eyes bleed. I changed it to something a lot more readable.
As well as that, in most of the classes I made tweaks to the structure and had the LLM replace all aliased variables (x ->) with meaningful variables,
or I did it by hand depending on the scale. I also changed the flow of how CheckInMonitor works, because its first implementation was some hard-to-read spaghetti. 