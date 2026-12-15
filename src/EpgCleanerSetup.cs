using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TvDatabase;

namespace EpgCleaner
{
  /// <summary>SetupTV-Sektion fuer EPG Cleaner &amp; Schedule Repair.</summary>
  public class EpgCleanerSetup : SetupTv.SectionSettings
  {
    private readonly NumericUpDown _keepDays;
    private readonly CheckBox _repairSchedules;
    private readonly CheckBox _repairPrograms;
    private readonly Label _hint;

    public EpgCleanerSetup()
    {
      Text = "EPG Cleaner & Schedule Repair";
      Width = 520;
      Height = 260;

      var lbl = new Label();
      lbl.Text = "Keep EPG entries the last number of days (older entries are removed after every EPG import):";
      lbl.Left = 12; lbl.Top = 14; lbl.Width = 470; lbl.Height = 34;
      Controls.Add(lbl);

      _keepDays = new NumericUpDown();
      _keepDays.Left = 12; _keepDays.Top = 52; _keepDays.Width = 70;
      _keepDays.Minimum = 0; _keepDays.Maximum = 365; _keepDays.Value = 9;
      Controls.Add(_keepDays);

      _repairSchedules = new CheckBox();
      _repairSchedules.Text = "Remove schedules whose channel no longer exists";
      _repairSchedules.Left = 12; _repairSchedules.Top = 90; _repairSchedules.Width = 470;
      Controls.Add(_repairSchedules);

      _repairPrograms = new CheckBox();
      _repairPrograms.Text = "Remove EPG entries whose channel no longer exists";
      _repairPrograms.Left = 12; _repairPrograms.Top = 118; _repairPrograms.Width = 470;
      Controls.Add(_repairPrograms);

      _hint = new Label();
      _hint.Left = 12; _hint.Top = 154; _hint.Width = 470; _hint.Height = 60;
      _hint.ForeColor = Color.Gray;
      _hint.Text = "The cleanup runs automatically when TV Server reports an EPG import (event ImportEpgPrograms). " +
                   "Settings are stored in the TV Server database.";
      Controls.Add(_hint);
    }

    public override void LoadSettings()
    {
      try
      {
        var layer = new TvBusinessLayer();
        _keepDays.Value = EpgCleanerPlugin.GetIntSetting(layer, "EpgCleaner_KeepDays", 9);
        _repairSchedules.Checked = EpgCleanerPlugin.GetBoolSetting(layer, "EpgCleaner_RepairSchedules", true);
        _repairPrograms.Checked = EpgCleanerPlugin.GetBoolSetting(layer, "EpgCleaner_RepairOrphanPrograms", true);
      }
      catch (System.Exception ex)
      {
        EpgCleanerPlugin.WriteLog("LoadSettings failed: {0}", ex.Message);
      }
    }

    public override void SaveSettings()
    {
      try
      {
        var layer = new TvBusinessLayer();
        EpgCleanerPlugin.SetSetting(layer, "EpgCleaner_KeepDays", ((int)_keepDays.Value).ToString(CultureInfo.InvariantCulture));
        EpgCleanerPlugin.SetSetting(layer, "EpgCleaner_RepairSchedules", _repairSchedules.Checked ? "true" : "false");
        EpgCleanerPlugin.SetSetting(layer, "EpgCleaner_RepairOrphanPrograms", _repairPrograms.Checked ? "true" : "false");
      }
      catch (System.Exception ex)
      {
        EpgCleanerPlugin.WriteLog("SaveSettings failed: {0}", ex.Message);
      }
    }
  }
}
