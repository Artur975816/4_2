using UnityEngine;

public sealed class SaveSystemRunner : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (FindFirstObjectByType<SaveSystemRunner>() != null) return;
        var runner = new GameObject("Save System Runner");
        DontDestroyOnLoad(runner);
        runner.AddComponent<SaveSystemRunner>();
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        _ = SaveSystem.TotalCoins;
        QualitySettings.SetQualityLevel(SaveSystem.QualityLevel);
        Debug.Log("JSON save path: " + SaveSystem.GetSavePath());
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveSystem.Save();
    }

    private void OnApplicationQuit()
    {
        SaveSystem.Save();
    }
}
