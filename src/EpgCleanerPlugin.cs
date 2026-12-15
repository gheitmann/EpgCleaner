using System;
using System.Globalization;
using System.IO;
using System.Threading;
using Gentle.Framework;
using TvControl;
using TvDatabase;
using TvEngine;
using TvEngine.Events;
using TvLibrary.Interfaces;

namespace EpgCleaner
{
  /// <summary>
  /// MediaPortal 1.39 clean-room rebuild of "EPG Cleaner &amp; Schedule Repair" (1.0.2.0, hurley):
  /// deletes old EPG entries from the TV Server database after an EPG import and removes
  /// orphaned schedules / EPG rows whose channel no longer exists.
  /// Settings are stored in the TV Server database (Setting table):
  ///   EpgCleaner_KeepDays (default 9), EpgCleaner_RepairSchedules (true), EpgCleaner_RepairOrphanPrograms (true)
  /// </summary>
  public class EpgCleanerPlugin : ITvServerPlugin
  {
    private ITvServerEvent _events;
    private static int _busy;

    private static readonly string LogFile = Path.Combine(
      Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                   "Team MediaPortal", "MediaPortal TV Server", "log"), "EpgCleaner.log");

    public static void WriteLog(string format, params object[] args)
    {
      try
      {
        Directory.CreateDirectory(Path.GetDirectoryName(LogFile));
        File.AppendAllText(LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " +
                                    string.Format(CultureInfo.InvariantCulture, format, args) + Environment.NewLine);
      }
      catch (Exception) { }
    }

    #region ITvServerPlugin

    public string Name
    {
      get { return "EPG Cleaner & Schedule Repair"; }
    }

    public string Version
    {
      get { return "1.0.2.999"; }
    }

    public string Author
    {
      get { return "hurley; MediaPortal 1.39 rebuild by gheitmann"; }
    }

    public bool MasterOnly
    {
      get { return true; }
    }

    public SetupTv.SectionSettings Setup
    {
      get { return new EpgCleanerSetup(); }
    }

    public void Start(IController controller)
    {
      try
      {
        _events = GlobalServiceProvider.Instance.Get<ITvServerEvent>();
        _events.OnTvServerEvent += OnTvServerEvent;
        WriteLog("EpgCleaner {0} started, event hook registered", Version);
      }
      catch (Exception ex)
      {
        WriteLog("EpgCleaner: Start failed: {0}", ex);
      }
    }

    public void Stop()
    {
      if (_events != null)
      {
        try { _events.OnTvServerEvent -= OnTvServerEvent; }
        catch (Exception) { }
        _events = null;
      }
      WriteLog("EpgCleaner stopped");
    }

    private void OnTvServerEvent(object sender, EventArgs eventArgs)
    {
      var args = eventArgs as TvServerEventArgs;
      if (args == null) return;
      if (args.EventType == TvServerEventType.ImportEpgPrograms)
      {
        WriteLog("event ImportEpgPrograms received -> running cleanup");
        RunCleanup();
      }
    }

    #endregion

    #region Settings

    public static int GetIntSetting(TvBusinessLayer layer, string tag, int defaultValue)
    {
      try
      {
        Setting s = layer.GetSetting(tag, defaultValue.ToString(CultureInfo.InvariantCulture));
        int v;
        if (int.TryParse(s.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return v;
      }
      catch (Exception) { }
      return defaultValue;
    }

    public static bool GetBoolSetting(TvBusinessLayer layer, string tag, bool defaultValue)
    {
      try
      {
        Setting s = layer.GetSetting(tag, defaultValue ? "true" : "false");
        bool v;
        if (bool.TryParse(s.Value, out v)) return v;
      }
      catch (Exception) { }
      return defaultValue;
    }

    public static void SetSetting(TvBusinessLayer layer, string tag, string value)
    {
      try
      {
        Setting s = layer.GetSetting(tag, value);
        s.Value = value;
        s.Persist();
      }
      catch (Exception ex)
      {
        WriteLog("cannot save setting {0}: {1}", tag, ex.Message);
      }
    }

    #endregion

    public static int RunCleanup()
    {
      if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return -1;
      try
      {
        int total = 0;
        var layer = new TvBusinessLayer();
        int keepDays = GetIntSetting(layer, "EpgCleaner_KeepDays", 9);
        if (keepDays < 0) keepDays = 0;
        bool repairSchedules = GetBoolSetting(layer, "EpgCleaner_RepairSchedules", true);
        bool repairPrograms = GetBoolSetting(layer, "EpgCleaner_RepairOrphanPrograms", true);

        if (repairSchedules)
          total += Exec("DELETE FROM schedule WHERE idChannel NOT IN (SELECT idChannel FROM channel)");
        if (repairPrograms)
          total += Exec("DELETE FROM program WHERE idChannel NOT IN (SELECT idChannel FROM channel)");

        DateTime cutoff = DateTime.Now.AddDays(-keepDays);
        string cut = cutoff.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        total += Exec("DELETE FROM program WHERE endTime < '" + cut + "'");

        SetSetting(layer, "EpgCleaner_LastRun", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        WriteLog("cleanup done: keepDays={0}, removed rows={1}, cutoff={2}", keepDays, total, cut);
        return total;
      }
      catch (Exception ex)
      {
        WriteLog("cleanup failed: {0}", ex);
        return -1;
      }
      finally
      {
        Interlocked.Exchange(ref _busy, 0);
      }
    }


    private static int Exec(string sql)
    {
      try
      {
        SqlStatement stmt = Broker.GetStatement(StatementType.Delete, sql);
        SqlResult res = stmt.Execute();
        WriteLog("  SQL ok ({0} rows): {1}", res.RowsAffected, sql);
        return res.RowsAffected;
      }
      catch (Exception ex)
      {
        WriteLog("  SQL failed: {0} -> {1}", sql, ex.Message);
        throw;
      }
    }
  }
}
