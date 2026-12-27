using System;
using System.IO;
using System.Text;
using UnityEngine;

// Only local data is used. PlayerPrefs stays compatible with previous APKs.
// Two rotating files protect each slot without overwriting its latest good copy.
internal static class FarmFiles
{
    internal sealed class Snapshot
    {
        public readonly string Json;
        public readonly DateTime Stamp;
        public readonly int Level;
        public readonly int Index;
        internal Snapshot(string json, long ticks, int level, int index)
        {
            Json = json;
            Stamp = new DateTime(ticks, DateTimeKind.Utc);
            Level = level;
            Index = index;
        }
    }

    internal static bool TryRead(string json, out SaveDataModel data)
    {
        data = null;
        if (string.IsNullOrWhiteSpace(json) || json[0] != '{' || json[json.Length-1] != '}'
            || !json.Contains("\"user\":") || !json.Contains("\"map\":") || !json.Contains("\"facility\":")
            || !json.Contains("\"itemcount\":") || !json.Contains("\"nyanko\":")) return false;
        try
        {
            var m = Nyanko.JSONSerializer.Deserialize<SaveDataModel>(json);
            if (m == null || m.version <= 0 || m.user == null || m.user.lv < 1
                || m.user.itemcount == null || m.user.itemcount.Length <= (int)ItemList.BREAD
                || m.map == null || m.field == null || m.field.map_id == null || m.field.time == null
                || m.field.item == null || m.field.map_id.Count != m.field.time.Count
                || m.field.map_id.Count != m.field.item.Count || m.facility == null
                || m.facility.item == null || m.facility.time == null || m.facility.completion_item == null
                || m.nyanko == null || m.nyanko.options == null || m.nyanko.workInfoTable == null) return false;
            data = m;
            return true;
        }
        catch (Exception) { return false; }
    }

    static string FileName(string dir, string slot, int index)
    {
        return Path.Combine(dir, slot + index + ".farm");
    }

    static Snapshot ReadOne(string dir, string slot, int i)
    {
        try
        {
            var path = FileName(dir, slot, i);
            if (!File.Exists(path)) return null;
            var blob = File.ReadAllText(path, Encoding.UTF8);
            int line = blob.IndexOf('\n');
            if (line < 0) return null;
            var parts = blob.Substring(0, line).Split(' ');
            long ticks;
            int count;
            if (parts.Length != 3 || parts[0] != "SA1" || !long.TryParse(parts[1], out ticks)
                || !int.TryParse(parts[2], out count) || count != blob.Length - line - 1) return null;
            var json = blob.Substring(line + 1);
            SaveDataModel data;
            return TryRead(json, out data) ? new Snapshot(json, ticks, data.user.lv, i) : null;
        }
        catch (Exception) { return null; }
    }

    internal static Snapshot Latest(string dir, string slot)
    {
        var a = ReadOne(dir, slot, 0);
        var b = ReadOne(dir, slot, 1);
        return a == null || (b != null && b.Stamp > a.Stamp) ? b : a;
    }

    internal static bool Put(string dir, string slot, string json)
    {
        SaveDataModel data;
        if (!TryRead(json, out data)) return false;
        Directory.CreateDirectory(dir);
        var last = Latest(dir, slot);
        int index = last == null ? 0 : 1 - last.Index;
        long stamp = DateTime.UtcNow.Ticks;
        if (last != null) stamp = Math.Max(stamp, last.Stamp.Ticks + 1);
        string path = FileName(dir, slot, index);
        string scratch = path + ".partial";
        var bytes = Encoding.UTF8.GetBytes("SA1 " + stamp + " " + json.Length + "\n" + json);
        using (var output = new FileStream(scratch, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            output.Write(bytes, 0, bytes.Length);
            output.Flush(true);
        }
        if (File.Exists(path)) File.Delete(path);
        File.Move(scratch, path);
        var stored = ReadOne(dir, slot, index);
        return stored != null && stored.Json == json;
    }
}

internal static class LocalFarm
{
    const string RateKey = "offline_fps";
    const string Manual = "manual";
    const string Auto = "auto";
    static float lastBackup = -300f;
    static string lastWritten;
    static string Root { get { return Path.Combine(Application.persistentDataPath, "FarmBackups"); } }
    public static int FrameRate { get { return PlayerPrefs.GetInt(RateKey,30) == 60 ? 60 : 30; } }
    public static void ToggleRate()
    {
        int fps = FrameRate == 30 ? 60 : 30;
        PlayerPrefs.SetInt(RateKey, fps);
        Application.targetFrameRate = fps;
        PlayerPrefs.Save();
        Debug.Log("Offline target FPS " + fps);
    }

    public static FarmFiles.Snapshot Slot()
    {
        try { return FarmFiles.Latest(Root, Manual); }
        catch (Exception e) { Debug.LogWarning("Offline backup access: " + e.Message); return null; }
    }

    public static void PrepareForLoad()
    {
        try
        {
            string current = SaveDataManager.GetSaveData();
            SaveDataModel model;
            if (FarmFiles.TryRead(current, out model))
            {
                if (PrefsAccessor.GetFirstActive()) { PrefsAccessor.SetFirstActive(true); PlayerPrefs.Save(); }
                return;
            }
            var fallback = FarmFiles.Latest(Root, Auto);
            string json = fallback != null ? fallback.Json : PlayerPrefs.GetString(SaveDataManager.BACKUP_SAVE_DATA_KEY, "");
            if (!FarmFiles.TryRead(json, out model)) return;
            if (!string.IsNullOrEmpty(current)) PlayerPrefs.SetString("savedata_recovery", current);
            PlayerPrefs.SetString(SaveDataManager.SAVE_DATA_KEY, json);
            PrefsAccessor.SetFirstActive(true);
            PlayerPrefs.Save();
            Debug.Log("Offline recovered last verified farm");
        }
        catch (Exception e) { Debug.LogWarning("Offline recovery unavailable: " + e.Message); }
    }

    public static void Checkpoint(bool force)
    {
        if (!SaveDataManager.LoadFinishFlag || FriendIslandController.In()) return;
        float now = Time.realtimeSinceStartup;
        if (!force && now - lastBackup < 180f) return;
        lastBackup = now;
        try
        {
            var current = SaveDataManager.GetSaveData();
            if (current == lastWritten) return;
            if (FarmFiles.Put(Root, Auto, current))
            {
                lastWritten = current;
                Debug.Log("Offline checkpoint verified");
            }
            else Debug.LogWarning("Offline checkpoint not written");
        }
        catch (Exception e) { Debug.LogWarning("Offline checkpoint failed: " + e.Message); }
    }

    public static bool Backup()
    {
        try
        {
            if (GameController.IsInGameScene())
            {
                if (!SaveDataManager.LoadFinishFlag || FriendIslandController.In() ||
                    TouchController.GetMovingModeFlag() || ObjectManager.m_MovingObject != null) return false;
                GameController.SaveAll();
            }
            if (!FarmFiles.Put(Root, Manual, SaveDataManager.GetSaveData())) return false;
            Debug.Log("Offline manual backup verified");
            return true;
        }
        catch (Exception e) { Debug.LogWarning("Offline manual backup failed: " + e.Message); return false; }
    }

    public static bool Restore(long expectedStamp)
    {
        if (GameController.IsInGameScene() || BootController.m_IsFirstPlay) return false;
        try
        {
            var stored = Slot();
            if (stored == null || expectedStamp != stored.Stamp.Ticks) return false;
            var current = SaveDataManager.GetSaveData();
            SaveDataModel old;
            // Keep the old farm as an undo slot before replacing the live one.
            if (current != stored.Json && FarmFiles.TryRead(current, out old))
            {
                if (!FarmFiles.Put(Root, Manual, current)) return false;
            }
            else if (current != stored.Json && !string.IsNullOrEmpty(current))
                PlayerPrefs.SetString("savedata_recovery", current);
            PlayerPrefs.SetString(SaveDataManager.SAVE_DATA_KEY, stored.Json);
            PrefsAccessor.SetFirstActive(true);
            PlayerPrefs.Save();
            Debug.Log("Offline manual restore verified");
            return SaveDataManager.GetSaveData() == stored.Json;
        }
        catch (Exception e) { Debug.LogWarning("Offline manual restore failed: " + e.Message); return false; }
    }
}
