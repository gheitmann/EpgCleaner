# EPG Cleaner & Schedule Repair for MediaPortal 1.39 TV Server

A MediaPortal **TV Server plugin** that runs after every EPG import
(`TvServerEventType.ImportEpgPrograms`) and

- deletes EPG entries older than a configurable number of days,
- removes **schedules whose channel no longer exists** (schedule repair),
- removes **EPG entries whose channel no longer exists**.

This is a **clean-room rebuild** of the old plugin "EPG Cleaner & Schedule
Repair" 1.0.2.0 (hurley, 2016; no public source) for MediaPortal 1.39.

## Version and package

| Item | Value |
|---|---|
| Version | **1.0.2.999** |
| Package | `dist/EpgCleaner-1.0.2.999-MP139.mpe1` - 1 payload file, 7.891 B, SHA-256 `ac7e64c277cbca17db24f6e041c47d0723da7472fefe43f18818dd9971344f0f` |
| Plugin | `%TvServerPlugins%\EpgCleaner.dll` - AnyCPU, 12.288 B, .NET Framework 4.7.2 (contains plugin + SetupTV section) |

## Settings

Stored in the TV Server database (`Setting` table), edited in **TV Server
Configuration > Plugins > EPG Cleaner & Schedule Repair**:

| Setting | Default | Meaning |
|---|---|---|
| `EpgCleaner_KeepDays` | 9 | keep EPG entries for the last N days; older entries (`endTime < now - N days`) are deleted |
| `EpgCleaner_RepairSchedules` | true | delete schedules whose `idChannel` is not in `channel` |
| `EpgCleaner_RepairOrphanPrograms` | true | delete EPG rows whose `idChannel` is not in `channel` |
| `EpgCleaner_LastRun` | - | timestamp of the last cleanup (written by the plugin) |

## Implementation

- `ITvServerPlugin` (`MasterOnly = true`), `Start(controller)` registers
  `OnTvServerEvent` via `GlobalServiceProvider.Instance.Get<ITvServerEvent>()`;
  `Stop()` unsubscribes.
- Cleanup is serialized (busy flag) and runs synchronously in the event handler:
  three Gentle `DELETE` statements (`Broker.GetStatement(StatementType.Delete, sql)`).
- Diagnostic log (independent of the TV Server log configuration):
  `C:\ProgramData\Team MediaPortal\MediaPortal TV Server\log\EpgCleaner.log`.

## Verification

Tested in the project's TV Server test host (`TvServerHost`) against the 1.39
TV Server libraries and a **cloned TV Server database** (`mptvdb_hermes_test`),
production TV Server / `MpTvDb` untouched.

| Check | Result |
|---|---|
| Build (MSBuild 18, .NET 4.7.2, AnyCPU) | 0 errors, `EpgCleaner.dll` 12.288 B |
| Host: load plugin | `ITvServerPlugin: EpgCleaner.EpgCleanerPlugin`, `Name=EPG Cleaner & Schedule Repair Version=1.0.2.999 Author=hurley; MediaPortal 1.39 rebuild by gheitmann MasterOnly=True`; Setup section `EpgCleaner.EpgCleanerSetup` present |
| Host: `Start(controller)` / `Stop()` | no exception |
| Host: event `ImportEpgPrograms` | cleanup ran: `SQL ok (1 rows): DELETE FROM schedule WHERE idChannel NOT IN (...)`; `SQL ok (0 rows): DELETE FROM program WHERE idChannel NOT IN (...)`; `SQL ok (805 rows): DELETE FROM program WHERE endTime < '2026-12-06 08:18:00'`; `cleanup done: keepDays=9, removed rows=806` |
| Test database before / after | program 4202 -> 3397 rows; synthetic orphan schedule (channel 9999) removed; synthetic old EPG row (30 days old) removed; synthetic future EPG row (tomorrow) kept; schedule 1 -> 0 |
| Settings | `EpgCleaner_KeepDays=9`, `EpgCleaner_RepairSchedules=true`, `EpgCleaner_RepairOrphanPrograms=true`, `EpgCleaner_LastRun=2026-12-15 08:18:00` written to the test database |

Not verified: the SetupTV configuration dialog itself (WinForms section compiles;
winforms UI is not exercised by the headless host) and a run inside the real
TV Server service (production instance is not touched).

Origin: see `NOTICE.md`.
