using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public int levelNumber = 1;
    public Button levelButton;

    private void Start() { RefreshLockState(); }

    public void RefreshLockState()
    {
        if (levelButton == null) levelButton = GetComponent<Button>();
        bool unlocked = SaveSystem.IsLevelUnlocked(levelNumber);
        if (levelButton != null) levelButton.interactable = unlocked;
    }

    public void LoadLevel()
    {
        if (!SaveSystem.IsLevelUnlocked(levelNumber)) return;
        string destination = "Level" + levelNumber;
        if (GameManager.Instance != null) GameManager.Instance.LoadScene(destination);
        else SceneManager.LoadScene(destination);
    }
}
