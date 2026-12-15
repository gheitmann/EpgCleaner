# NOTICE

EPG Cleaner & Schedule Repair for MediaPortal 1.39 is a clean-room rebuild of
the MediaPortal TV Server plugin "EPG Cleaner & Schedule Repair" 1.0.2.0 by
hurley (20 May 2016), whose source code is not publicly available.

- Original repository entry: MediaPortal Extensions, "Plugins / Television /
  EPG Cleaner & Schedule Repair", version 1.0.2.0 (hurley)
- Forum thread: https://forum.team-mediaportal.com/threads/plugin-epg-cleaner-schedule-repair.133416

This rebuild contains no code of the original; it re-implements the idea
(removing old EPG data after EPG imports and repairing schedules / EPG rows
whose channel no longer exists) using the MediaPortal 1.39 TV Server plugin
interfaces (`ITvServerPlugin`, `ITvServerEvent`, `SetupTv.SectionSettings`,
`TvDatabase.TvBusinessLayer`, Gentle statements).

No licence restrictions apply to this rebuild; MediaPortal is a trademark of
its respective owners. This rebuild is not affiliated with or endorsed by the
MediaPortal team.
