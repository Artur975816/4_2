using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Moss and Moon/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level")]
    [Min(1)] public int levelNumber = 1;
    public string sceneName = "Level1";
    [Min(0)] public int targetEnemyCount = 4;
    [Min(1)] public int timeLimitSeconds = 90;
    [Min(0)] public int requiredCoins = 0;
    public Vector2[] enemySpawnPoints = new Vector2[0];
    [TextArea] public string goalDescription = "Collect the coins and reach the portal.";

    [Header("Data Assets")]
    public PlayerStatsData playerStats;
    public EnemyStatsData enemyStats;
    public ItemStatsData itemStats;
}
