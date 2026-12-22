using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Nocxur.Save
{
    [Serializable]
    public class SettingsData
    {
        public string lang = "id";
        public bool sound = true;
        public bool dashEnabled = true;
        public bool vibration = true;
        public bool shake = true;
        public bool showDamage = true;
        public bool music = true;
        public bool colorblind;
        public float musicVol = 0.7f;
        public float sfxVol = 0.8f;
        public float joystickSize = 1f;
        public float textScale = 1f;
        public int fpsCap = 60;
        public string effectQuality = "full";
    }

    [Serializable]
    public class RecentRun
    {
        public string area, character, cause;
        public int time, level;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int coins;
        public int researchPoints;
        public Dictionary<string, int> researchOwned = new Dictionary<string, int>();
        public int classPoints;
        public Dictionary<string, int> classPaths = new Dictionary<string, int>();
        public List<string> unlockedCharacters = new List<string> { "lira" };
        public List<string> areasCleared = new List<string>();
        public Dictionary<string, int> areaBest = new Dictionary<string, int>();
        public List<string> journal = new List<string>();
        public List<string> bookSeen = new List<string> { "lightArrow" };
        public List<string> bookmarksFusion = new List<string>();
        public SettingsData settings = new SettingsData();
        public int totalRuns;
        public bool tutorialDone;
        public List<RecentRun> recentRuns = new List<RecentRun>();
        public int totalKills;
        public int totalWins;
        public string selectedCharacter = "lira";
        public string selectedArea = "hutanSenja";
        public string selectedTrial = "none";
    }

    [Serializable]
    public sealed class WrappedSave
    {
        public string payload;
        public string checksum;
    }

    // Local save with version and checksum. Mirrors the web build save format
    // conceptually (tampered payloads are rejected and defaults restored).
    public static class SaveSystem
    {
        public static string SavePath => Path.Combine(Application.persistentDataPath, "nocxur_save.json");
        public static string RestorePath => Path.Combine(Application.persistentDataPath, "nocxur_restore.json");

        public static uint Checksum(string text)
        {
            unchecked
            {
                uint hash = 2166136261u;
                foreach (char c in text)
                {
                    hash ^= c;
                    hash *= 16777619u;
                }
                return hash;
            }
        }

        public static string Serialize(SaveData save)
        {
            string payload = JsonUtility.ToJson(save);
            var wrapped = new WrappedSave { payload = payload, checksum = Checksum(payload).ToString("x8") };
            return JsonUtility.ToJson(wrapped);
        }

        public static SaveData Deserialize(string raw)
        {
            try
            {
                var wrapped = JsonUtility.FromJson<WrappedSave>(raw);
                if (wrapped == null || string.IsNullOrEmpty(wrapped.payload)) return null;
                if (Checksum(wrapped.payload).ToString("x8") != wrapped.checksum) return null;
                var save = JsonUtility.FromJson<SaveData>(wrapped.payload);
                if (save == null || save.version != 1) return null;
                Normalize(save);
                return save;
            }
            catch
            {
                return null;
            }
        }

        private static void Normalize(SaveData save)
        {
            if (save.researchOwned == null) save.researchOwned = new Dictionary<string, int>();
            if (save.classPaths == null) save.classPaths = new Dictionary<string, int>();
            if (save.unlockedCharacters == null || save.unlockedCharacters.Count == 0) save.unlockedCharacters = new List<string> { "lira" };
            if (save.areasCleared == null) save.areasCleared = new List<string>();
            if (save.areaBest == null) save.areaBest = new Dictionary<string, int>();
            if (save.journal == null) save.journal = new List<string>();
            if (save.bookSeen == null) save.bookSeen = new List<string> { "lightArrow" };
            if (save.bookmarksFusion == null) save.bookmarksFusion = new List<string>();
            if (save.settings == null) save.settings = new SettingsData();
        }

        public static SaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    var save = Deserialize(File.ReadAllText(SavePath));
                    if (save != null) return save;
                }
                string backupPath = SavePath + ".bak";
                if (File.Exists(backupPath))
                {
                    var backup = Deserialize(File.ReadAllText(backupPath));
                    if (backup != null) return backup;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("Save load failed, using defaults: " + e.Message);
            }
            return new SaveData();
        }

        public static void Persist(SaveData save)
        {
            try
            {
                string tmp = SavePath + ".tmp";
                File.WriteAllText(tmp, Serialize(save));
                if (File.Exists(SavePath))
                {
                    string current = File.ReadAllText(SavePath);
                    if (Deserialize(current) != null) File.Copy(SavePath, SavePath + ".bak", true);
                    File.Delete(SavePath);
                }
                File.Move(tmp, SavePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Save persist failed: " + e.Message);
            }
        }

        public static void WriteRestore(string json)
        {
            try { File.WriteAllText(RestorePath, json); }
            catch { /* restore point is best effort */ }
        }

        public static string ReadRestore()
        {
            try
            {
                if (!File.Exists(RestorePath)) return null;
                return File.ReadAllText(RestorePath);
            }
            catch { return null; }
        }

        public static void ClearRestore()
        {
            try { if (File.Exists(RestorePath)) File.Delete(RestorePath); } catch { }
        }
    }
}
