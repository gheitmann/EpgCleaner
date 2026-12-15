# EPG Cleaner & Schedule Repair 1.0.2.0 — Rebuild-Worksheet (MediaPortal 1.39)

## Ausgangslage

| | |
|---|---|
| Original | "EPG Cleaner & Schedule Repair" 1.0.2.0, hurley, 20.05.2016 (Plugins / Television), keine Quelle verfuegbar |
| Forum | https://forum.team-mediaportal.com/threads/plugin-epg-cleaner-schedule-repair.133416 |
| Plan | Neubau (S): ITvServerPlugin, Event-Hook ImportEpgPrograms, SetupTV-Sektion, DB-Settings |

## Umsetzung (C#)

- `src/EpgCleanerPlugin.cs`: `ITvServerPlugin` (Name, Version 1.0.2.999, Author, MasterOnly=true, Setup).
  Start haengt sich per `GlobalServiceProvider.Instance.Get<ITvServerEvent>()` an `OnTvServerEvent`; bei `TvServerEventType.ImportEpgPrograms` laeuft `RunCleanup()` (Busy-Guard per Interlocked):
  1. `DELETE FROM schedule WHERE idChannel NOT IN (SELECT idChannel FROM channel)`
  2. `DELETE FROM program WHERE idChannel NOT IN (SELECT idChannel FROM channel)`
  3. `DELETE FROM program WHERE endTime < '<now - KeepDays>'`
  ausgefuehrt per `Broker.GetStatement(StatementType.Delete, sql).Execute()`, Zeilen ueber `SqlResult.RowsAffected`.
  Einstellungen in der Setting-Tabelle (`EpgCleaner_KeepDays`=9, `EpgCleaner_RepairSchedules`=true, `EpgCleaner_RepairOrphanPrograms`=true, `EpgCleaner_LastRun`).
  Eigenes Log: `...\MediaPortal TV Server\log\EpgCleaner.log`.
- `src/EpgCleanerSetup.cs`: `SetupTv.SectionSettings` mit NumericUpDown (0-365 Tage) + 2 Checkboxen, Load/SaveSettings ueber TvBusinessLayer.
- Build: MSBuild 18, .NET 4.7.2, AnyCPU, Referenzen aus `runtime-tv-server\bin` -> 0 Fehler, `EpgCleaner.dll` 12.288 B.

## Tests (TV-Server-Testrahmen)

| Schritt | Ergebnis |
|---|---|
| DB-Klon | `tvdb_clone.exe` -> `mptvdb_hermes_test`, 30 Tabellen, program 4200 Zeilen |
| Testdaten | `HERMES_OLD_TEST` (endTime vor 30 Tagen), `HERMES_FUTURE_TEST` (morgen), Schedule `HERMES_ORPHAN` mit idChannel=9999 -> program 4202, schedule 1 |
| Host | `TvServerHost EpgCleaner.dll --event ImportEpgPrograms --wait 1500 --stop`: Start/Stop ohne Exception, Event gefeuert, Setup-Sektion erkannt |
| Cleanup-Log | schedule orphan: 1 Zeile; program orphan: 0; alte EPG: 805 Zeilen; gesamt 806 |
| DB danach | program 3397 (HERMES_FUTURE_TEST vorhanden, HERMES_OLD_TEST weg), schedule 0, Setting-Zeilen EpgCleaner_* vorhanden |

Nicht geprueft: SetupTV-Dialog-UI, Lauf im echten TV-Server-Dienst.

## Paket

`tools/build_template.py` (NS `5e8c3a7d-2b4f-4d9a-9c1e-7f6a0b8d2c3e`, Version 1.0.2.999, Ziel `%TvServerPlugins%\EpgCleaner.dll`), MpeIndex `installable=1`,
`tools/package.py` -> 1 Datei, 7.891 B, SHA-256 `ac7e64c277cbca17db24f6e041c47d0723da7472fefe43f18818dd9971344f0f`.
