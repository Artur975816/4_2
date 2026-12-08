using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public LevelData ActiveLevelData { get; private set; }
    public int Coins { get; private set; }
    public int LevelCoinsCollected { get; private set; }
    public int LevelCoinsRequired { get; private set; }
    public bool HasCollectedAllLevelCoins => LevelCoinsCollected >= LevelCoinsRequired;
    public int Lives { get; private set; } = 3;
    public int JumpsUsed { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsFinished { get; private set; }
    public bool IsGameOver { get; private set; }
    Vector3 checkpointPosition;
    bool hasCheckpoint;
    string checkpointScene;
    string lastSceneName;
    Coroutine victoryReturn;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Time.timeScale = 1f;
        Debug.Log(SaveSystem.GetSavePath());
        lastSceneName = SceneManager.GetActiveScene().name;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string previousScene = lastSceneName;
        lastSceneName = scene.name;
        if (!TryGetLevelNumber(scene.name, out _)) return;

        Coins = 0;
        LevelCoinsCollected = 0;
        LevelCoinsRequired = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        ActiveLevelData = Resources.Load<LevelData>("LevelData/" + scene.name);
        if (ActiveLevelData != null && ActiveLevelData.requiredCoins > 0) LevelCoinsRequired = ActiveLevelData.requiredCoins;
        IsPaused = false;
        IsFinished = false;
        IsGameOver = false;
        Time.timeScale = 1f;
        if (previousScene == "MainMenu" || previousScene == "LevelSelect") Lives = 3;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        checkpointPosition = player.transform.position;
        checkpointScene = scene.name;
        hasCheckpoint = true;
        if (player.GetComponent<Assignment6.Health>() == null || player.GetComponent<Shooter1>() == null)
            Debug.LogError($"{scene.name} Player is missing authored Health or Shooter components. Run the Mobile UI authoring tool once.");
        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        if (ActiveLevelData != null) LevelDataLoader.Apply(ActiveLevelData);
        if (ActiveLevelData != null && UIManager.Instance != null)
            UIManager.Instance.ShowMessage(ActiveLevelData.goalDescription);
    }

    public void AddCoin(int amount = 1)
    {
        Coins += amount;
        LevelCoinsCollected = Mathf.Min(LevelCoinsRequired, LevelCoinsCollected + 1);
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
    }

    public void NotifyJump()
    {
        JumpsUsed++;
    }

    public void LoseLife()
    {
        if (IsFinished) return;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 deathPosition = player.transform.position;
            var camera = Camera.main;
            // Falls below the pit are off-screen; show the burst where the player reappears.
            if (camera != null && camera.WorldToViewportPoint(deathPosition).y < 0f && hasCheckpoint)
                deathPosition = checkpointPosition;
            JuicePass.Current?.Death(deathPosition);
        }
        Lives--;
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
        if (Lives <= 0) GameOver();
        else
        {
            Assignment6.A6Audio.PlayDeath();
            RespawnAtCheckpoint();
        }
    }

    public void RegisterCheckpoint(Vector3 position)
    {
        checkpointPosition = position;
        checkpointScene = SceneManager.GetActiveScene().name;
        hasCheckpoint = true;
    }

    private void RespawnAtCheckpoint()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || !hasCheckpoint || checkpointScene != SceneManager.GetActiveScene().name)
        {
            RestartCurrentLevel();
            return;
        }
        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = checkpointPosition;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        else player.transform.position = checkpointPosition;
        player.GetComponent<PlayerMovement>()?.ResetAfterRespawn();
        var health = player.GetComponent<Assignment6.Health>();
        if (health != null) health.RestoreAfterRespawn();
    }

    public void WinLevel() => WinLevel("LevelSelect");

    public void WinLevel(string destinationScene, bool playDefaultSound = true)
    {
        if (IsFinished) return;
        IsFinished = true;
        if (TryGetLevelNumber(SceneManager.GetActiveScene().name, out int level))
            SaveSystem.CompleteLevel(level);
        SaveSystem.SetBestScore(Coins);
        SaveSystem.Save();
        if (playDefaultSound) Assignment6.A6Audio.PlayWin();
        var player = GameObject.FindGameObjectWithTag("Player");
        var animator = player != null ? player.GetComponent<Animator>() : null;
        if (player != null) JuicePass.Current?.Win(player.transform.position);
        if (animator != null) animator.SetTrigger("Victory");
        ApplyGameplayTime();
        victoryReturn = StartCoroutine(ReturnAfterVictory(destinationScene));
    }

    IEnumerator ReturnAfterVictory(string destinationScene)
    {
        yield return new WaitForSecondsRealtime(.45f);
        if (UIManager.Instance != null) UIManager.Instance.ShowWin();
        yield return new WaitForSecondsRealtime(1.85f);
        victoryReturn = null;
        if (TryGetLevelNumber(destinationScene, out _) && ReleaseAds.Instance != null)
            ReleaseAds.Instance.BetweenLevels(() => LoadScene(destinationScene));
        else LoadScene(destinationScene);
    }

    public void GameOver()
    {
        if (IsFinished) return;
        IsFinished = true;
        IsGameOver = true;
        Assignment6.A6Audio.PlayLose();
        SaveSystem.SetBestScore(Coins);
        SaveSystem.Save();
        var player = GameObject.FindGameObjectWithTag("Player");
        var animator = player != null ? player.GetComponent<Animator>() : null;
        if (animator != null) animator.SetTrigger("Dead");
        ApplyGameplayTime();
        if (UIManager.Instance != null) UIManager.Instance.ShowGameOver();
    }

    public bool ReviveFromReward()
    {
        if (!IsGameOver) return false;
        IsGameOver = IsFinished = false;
        Lives = 1;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.TryGetComponent<Animator>(out var animator))
        {
            animator.Rebind();
            animator.Update(0f);
        }
        RespawnAtCheckpoint();
        if (UIManager.Instance != null)
        {
            if (UIManager.Instance.gameOverPanel != null) UIManager.Instance.gameOverPanel.SetActive(false);
            UIManager.Instance.RefreshHUD();
        }
        ApplyGameplayTime();
        return true;
    }

    public void TogglePause()
    {
        if (IsFinished) return;
        IsPaused = !IsPaused;
        if (IsPaused) JuicePass.Current?.CancelImpact();
        ApplyGameplayTime();
        AudioManager.Instance?.SetPaused(IsPaused);
        if (UIManager.Instance != null) UIManager.Instance.ShowPause(IsPaused);
    }

    public void RestartCurrentLevel()
    {
        CancelVictoryReturn();
        JuicePass.Current?.CancelImpact();
        Time.timeScale = 1f;
        IsPaused = false;
        IsFinished = false;
        AudioManager.Instance?.SetPaused(false);
        Lives = 3;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(string sceneName)
    {
        if (TryGetLevelNumber(sceneName, out int level) && !SaveSystem.IsLevelUnlocked(level)) return;
        CancelVictoryReturn();
        JuicePass.Current?.CancelImpact();
        Time.timeScale = 1f;
        IsPaused = false;
        IsFinished = false;
        AudioManager.Instance?.SetPaused(false);
        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextLevel()
    {
        string current = SceneManager.GetActiveScene().name;
        if (TryGetLevelNumber(current, out int level) && level < SaveSystem.LastLevel)
            LoadScene("Level" + (level + 1));
        else LoadScene("LevelSelect");
    }

    private static bool TryGetLevelNumber(string sceneName, out int level)
    {
        level = sceneName switch { "Level1" => 1, "Level2" => 2, "Level3" => 3, _ => 0 };
        return level != 0;
    }

    private void CancelVictoryReturn()
    {
        if (victoryReturn == null) return;
        StopCoroutine(victoryReturn);
        victoryReturn = null;
    }

    public void ReturnToMenu() => LoadScene("MainMenu");

    public void ApplyGameplayTime()
    {
        Time.timeScale = IsPaused || IsFinished ||
                         (JuicePass.Current != null && JuicePass.Current.IsHitStopped) ? 0f : 1f;
    }
}
