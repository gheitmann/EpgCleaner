# -*- coding: utf-8 -*-
"""EPG Cleaner & Schedule Repair 1.0.3.999: MpeIndex-Template (TV-Server-Plugin)."""
from __future__ import annotations

import copy
import os
import uuid
import xml.etree.ElementTree as ET

ROOT = r"C:\OpenCode\EpgCleaner"
SECTIONS = r"C:\OpenCode\MPCleaner\packaging\sections.xml"
OUT = os.path.join(ROOT, "packaging", "template.xml")
NS = uuid.UUID("5e8c3a7d-2b4f-4d9a-9c1e-7f6a0b8d2c3e")
VERSION = (1, 0, 2, 999)

FILES = [
    (r"bin\Release\EpgCleaner.dll", "%TvServerPlugins%\\EpgCleaner.dll", "TV Server plugin (plugin + SetupTV section)"),
]


def version(parent, major, minor, build, revision):
    for tag, value in (("Major", major), ("Minor", minor), ("Build", build), ("Revision", revision)):
        ET.SubElement(parent, tag).text = str(value)
    return parent


root = ET.Element("PackageClass")
ET.SubElement(root, "Version").text = "2.0"
deps = ET.SubElement(ET.SubElement(root, "Dependencies"), "Items")
dep = ET.SubElement(deps, "DependencyItem")
ET.SubElement(dep, "Type").text = "MediaPortal"
ET.SubElement(dep, "Id")
version(ET.SubElement(dep, "MinVersion"), 1, 4, 0, 0)
version(ET.SubElement(dep, "MaxVersion"), 1, 999, 999, 999)
ET.SubElement(dep, "WarnOnly").text = "true"
ET.SubElement(dep, "Message").text = "EPG Cleaner & Schedule Repair 1.0.3.999 targets MediaPortal 1.39 TV Server. Other releases are unverified."
ET.SubElement(dep, "Name").text = "MediaPortal"
ET.SubElement(dep, "Condition").text = "None"

sections = copy.deepcopy(ET.parse(SECTIONS).getroot())
for el in sections.iter("Value"):
    if el.text:
        el.text = el.text.replace("MPCleaner", "EpgCleaner")
root.append(sections)

general = ET.SubElement(root, "GeneralInfo")
ET.SubElement(general, "Name").text = "EPG Cleaner & Schedule Repair 1.0.2 (MP 1.39 TV Server)"
ET.SubElement(general, "Id").text = str(NS)
ET.SubElement(general, "Author").text = "hurley; MediaPortal 1.39 rebuild by gheitmann"
ET.SubElement(general, "HomePage").text = "https://github.com/gheitmann/EpgCleaner"
ET.SubElement(general, "ForumPage").text = "https://forum.team-mediaportal.com/threads/plugin-epg-cleaner-schedule-repair.133416"
ET.SubElement(general, "UpdateUrl")
version(ET.SubElement(general, "Version"), *VERSION)
ET.SubElement(general, "ExtensionDescription").text = (
    "EPG Cleaner & Schedule Repair is a TV Server plugin: after an EPG import (TV Server event "
    "ImportEpgPrograms) it removes old EPG entries from the database and deletes schedules and EPG "
    "rows whose channel no longer exists. Keep-days and repair switches are configured in the "
    "plugin's section in TV Server Configuration and stored in the TV Server database "
    "(EpgCleaner_KeepDays, EpgCleaner_RepairSchedules, EpgCleaner_RepairOrphanPrograms). "
    "Clean-room rebuild for MediaPortal 1.39 of EPG Cleaner & Schedule Repair (hurley).")
ET.SubElement(general, "VersionDescription").text = (
    "1.0.3.999: clean-room rebuild for MediaPortal 1.39 TV Server (the original 1.0.2.0 has no public source). "
    "ITvServerPlugin (MasterOnly), SetupTv.SectionSettings section, AnyCPU, .NET 4.7.2. Verified in the TV Server "
    "plugin test host (TvServerHost) against the 1.39 TV Server libraries and a cloned TV Server database: "
    "the ImportEpgPrograms event ran the cleanup (deleted old EPG rows and an orphan schedule; future rows kept, "
    "settings persisted). No full TV Server service run.")
ET.SubElement(general, "DevelopmentStatus").text = "Stable"
ET.SubElement(general, "OnlineLocation")
ET.SubElement(general, "ReleaseDate").text = "2026-12-15T00:00:00"
ET.SubElement(general, "Tags").text = "tvserver,epg,cleanup,schedule"
ET.SubElement(general, "Location")
ET.SubElement(general, "PlatformCompatibility").text = "AnyCPU"

params = ET.SubElement(ET.SubElement(general, "Params"), "Items")
for name, value, kind in (("Icon", "", "File"), ("Online Icon", "", "String"),
                          ("Configuration file", "", "Template"),
                          ("Online Screenshots", "", "String"),
                          ("Force to uninstall on update", "no", "Bool")):
    param = ET.SubElement(params, "SectionParam", Name=name)
    ET.SubElement(param, "Value").text = value
    ET.SubElement(param, "ValueType").text = kind

items = ET.SubElement(ET.SubElement(root, "Groups"), "Items")
group = ET.SubElement(items, "GroupItem", Name="TVServer")
ET.SubElement(group, "ParentGroup")
ET.SubElement(group, "DisplayName").text = "TVServer"
ET.SubElement(group, "DefaulChecked").text = "true"
ET.SubElement(group, "Description").text = "TV Server plugin files (%TvServerPlugins%)"
file_items = ET.SubElement(ET.SubElement(group, "Files"), "Items")
for local, destination, _ in FILES:
    full = os.path.join(ROOT, local)
    assert os.path.exists(full), full
    item = ET.SubElement(file_items, "FileItem", InstallType="CopyFile", SystemFile="false", Modified="true")
    ET.SubElement(item, "Param1")
    ET.SubElement(item, "UpdateOption").text = "AlwaysOverwrite"
    ET.SubElement(item, "LocalFileName").text = "..\\" + local
    uid = uuid.uuid5(NS, local)
    ET.SubElement(item, "ZipFileName").text = "Installer{CopyFile}\\{%s}-%s" % (uid, os.path.basename(local))
    ET.SubElement(item, "DestinationFilename").text = destination

os.makedirs(os.path.dirname(OUT), exist_ok=True)
ET.ElementTree(root).write(OUT, encoding="utf-8", xml_declaration=True)
print("%d payload entries -> %s" % (len(FILES), OUT))
