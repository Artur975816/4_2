using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public TMP_Text coinsText;
    public TMP_Text livesText;
    public UnityEngine.UI.Text coinsLegacyText;
    public UnityEngine.UI.Text livesLegacyText;
    public UnityEngine.UI.Text messageText;
    Coroutine messageRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        HideAllResultPanels();
        RefreshHUD();
    }

    private void HideAllResultPanels()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void RefreshHUD()
    {
        var game = GameManager.Instance;
        string coins = ReleaseLanguage.Get("Coins") + $": {game?.LevelCoinsCollected ?? 0}/{game?.LevelCoinsRequired ?? 0}";
        string lives = ReleaseLanguage.Get("Lives") + $": {game?.Lives ?? 3}";
        if (coinsText != null) coinsText.text = coins;
        if (livesText != null) livesText.text = lives;
        if (coinsLegacyText != null) coinsLegacyText.text = coins;
        if (livesLegacyText != null) livesLegacyText.text = lives;
    }

    public void ShowMessage(string message)
    {
        if (messageText == null) return;
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(HideMessage());
    }

    System.Collections.IEnumerator HideMessage()
    {
        yield return new WaitForSecondsRealtime(2.2f);
        if (messageText != null) messageText.gameObject.SetActive(false);
    }

    public void ShowPause(bool paused)
    {
        if (pausePanel != null) pausePanel.SetActive(paused);
    }

    public void ShowWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void Resume()
    {
        if (GameManager.Instance != null) GameManager.Instance.TogglePause();
        else Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        if (GameManager.Instance != null) GameManager.Instance.RestartCurrentLevel();
        else { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    }

    public void LoadScene(string sceneName)
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadScene(sceneName);
        else { Time.timeScale = 1f; SceneManager.LoadScene(sceneName); }
    }

    public void LoadNextLevel()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadNextLevel();
        else
        {
            Time.timeScale = 1f;
            string current = SceneManager.GetActiveScene().name;
            string next = current == "Level1" ? "Level2" : current == "Level2" ? "Level3" : "MainMenu";
            SceneManager.LoadScene(next);
        }
    }

    public void LoadLevelSelect() => LoadScene("LevelSelect");

    public void QuitGame() => Application.Quit();
}
