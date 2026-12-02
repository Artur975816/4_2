using System;
using System.IO;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public int totalCoins;
    public int highestCompletedLevel;
    public int bestScore;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.8f;
    public int qualityLevel = 2;
    public int languageIndex = 0;
}

public static class SaveSystem
{
    public const int LastLevel = 3;
    private static GameSaveData data;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearCachedSave() => data = null;

    private static GameSaveData Defaults()
    {
        return new GameSaveData();
    }

    private static void EnsureLoaded()
    {
        if (data != null) return;

        foreach (string path in new[] { SavePath, SavePath + ".tmp", SavePath + ".bak" })
        {
            if (!File.Exists(path)) continue;
            try
            {
                data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
                if (data != null) break;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Could not read save " + Path.GetFileName(path) + ": " + e.Message);
            }
        }

        data ??= Defaults();
        // Old saves contain unlocked buttons, but no record of completed levels.
        // JsonUtility keeps the other saved fields and starts this new counter at zero.
        data.highestCompletedLevel = Mathf.Clamp(data.highestCompletedLevel, 0, LastLevel);
        data.totalCoins = Mathf.Max(0, data.totalCoins);
        data.bestScore = Mathf.Max(0, data.bestScore);
        data.musicVolume = Mathf.Clamp01(data.musicVolume);
        data.sfxVolume = Mathf.Clamp01(data.sfxVolume);
        data.qualityLevel = Mathf.Clamp(data.qualityLevel, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        data.languageIndex = Mathf.Max(0, data.languageIndex);
    }

    public static int TotalCoins { get { EnsureLoaded(); return data.totalCoins; } }
    public static int BestScore { get { EnsureLoaded(); return data.bestScore; } }
    public static float MusicVolume { get { EnsureLoaded(); return data.musicVolume; } }
    public static float SfxVolume { get { EnsureLoaded(); return data.sfxVolume; } }
    public static int QualityLevel { get { EnsureLoaded(); return data.qualityLevel; } }
    public static int LanguageIndex { get { EnsureLoaded(); return data.languageIndex; } }

    public static bool IsLevelUnlocked(int level)
    {
        EnsureLoaded();
        return level >= 1 && level <= LastLevel && level <= data.highestCompletedLevel + 1;
    }

    public static void AddTotalCoins(int amount)
    {
        EnsureLoaded();
        data.totalCoins = Mathf.Max(0, data.totalCoins + amount);
        Save();
    }

    public static void CompleteLevel(int level)
    {
        EnsureLoaded();
        if (level != data.highestCompletedLevel + 1 || level > LastLevel) return;
        data.highestCompletedLevel = level;
        Save();
    }

    public static void SetBestScore(int score)
    {
        EnsureLoaded();
        if (score > data.bestScore)
        {
            data.bestScore = score;
            Save();
        }
    }

    public static void SetMusicVolume(float value)
    {
        EnsureLoaded();
        data.musicVolume = Mathf.Clamp01(value);
        Save();
    }

    public static void SetSfxVolume(float value)
    {
        EnsureLoaded();
        data.sfxVolume = Mathf.Clamp01(value);
        Save();
    }

    public static void SetQualityLevel(int value)
    {
        EnsureLoaded();
        data.qualityLevel = Mathf.Clamp(value, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        QualitySettings.SetQualityLevel(data.qualityLevel);
        Save();
    }

    public static void SetLanguageIndex(int value)
    {
        EnsureLoaded();
        data.languageIndex = Mathf.Max(0, value);
        Save();
    }

    public static void Save()
    {
        EnsureLoaded();
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string tempPath = SavePath + ".tmp";
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(tempPath, json);
            if (File.Exists(SavePath))
                File.Replace(tempPath, SavePath, SavePath + ".bak");
            else
                File.Move(tempPath, SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Could not save game data: " + e.Message);
        }
    }

    public static void ResetProgress()
    {
        EnsureLoaded();
        float music = data.musicVolume;
        float sfx = data.sfxVolume;
        int quality = data.qualityLevel;
        int language = data.languageIndex;
        data = Defaults();
        data.musicVolume = music;
        data.sfxVolume = sfx;
        data.qualityLevel = quality;
        data.languageIndex = language;
        Save();
    }

    public static string GetSavePath()
    {
        return SavePath;
    }
}
