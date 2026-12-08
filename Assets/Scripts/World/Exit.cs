using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Exit : MonoBehaviour
{
    private bool activated;

    private void Start() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player") || GameManager.Instance == null) return;
        if (!GameManager.Instance.HasCollectedAllLevelCoins)
        {
            if (UIManager.Instance != null) UIManager.Instance.ShowMessage(ReleaseLanguage.Get("Collect all coins to open the portal!"));
            return;
        }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        int nextLevel = scene == "Level1" ? 2 : scene == "Level2" ? 3 : 0;
        activated = true;
        GameManager.Instance.WinLevel(nextLevel > 0 ? "Level" + nextLevel : "LevelSelect");
    }
}
