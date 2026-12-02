using System.Collections.Generic;
using UnityEngine;

public static class LevelDataLoader
{
    public static LevelData LoadForScene(string sceneName)
    {
        LevelData[] all = Resources.LoadAll<LevelData>("LevelData");
        foreach (LevelData level in all)
            if (level != null && (level.sceneName == sceneName || "Level" + level.levelNumber == sceneName))
                return level;
        Debug.LogWarning("No LevelData asset found for " + sceneName);
        return null;
    }

    public static void Apply(LevelData level)
    {
        if (level == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && level.playerStats != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.speed = level.playerStats.movementSpeed;
                movement.jumpHeight = level.playerStats.jumpHeight;
            }

            Assignment6.Health health = player.GetComponent<Assignment6.Health>();
            if (health != null) health.SetMaxHealth(level.playerStats.maxHealth);
        }

        if (level.itemStats != null)
            foreach (Coin coin in Object.FindObjectsByType<Coin>(FindObjectsSortMode.None))
                coin.value = level.itemStats.coinValue;

        if (level.enemyStats != null)
        {
            EnemyStatsData stats = level.enemyStats;
            foreach (PatrollerEnemy enemy in Object.FindObjectsByType<PatrollerEnemy>(FindObjectsSortMode.None))
                enemy.ApplyBalance(stats.patrolSpeed, stats.chaseSpeed, stats.visionRange, stats.damage);
            foreach (ShooterEnemy enemy in Object.FindObjectsByType<ShooterEnemy>(FindObjectsSortMode.None))
                enemy.ApplyBalance(stats.visionRange, stats.damage);
            foreach (ChargerEnemy enemy in Object.FindObjectsByType<ChargerEnemy>(FindObjectsSortMode.None))
                enemy.ApplyBalance(stats.visionRange, stats.damage);
            BossController boss = Object.FindFirstObjectByType<BossController>();
            if (boss != null) boss.SetMaxHealth(stats.bossMaxHealth);
        }

        if (level.enemySpawnPoints != null && level.enemySpawnPoints.Length > 0)
        {
            var enemies = new List<Transform>();
            foreach (PatrollerEnemy enemy in Object.FindObjectsByType<PatrollerEnemy>(FindObjectsSortMode.None)) enemies.Add(enemy.transform);
            foreach (ShooterEnemy enemy in Object.FindObjectsByType<ShooterEnemy>(FindObjectsSortMode.None)) enemies.Add(enemy.transform);
            foreach (ChargerEnemy enemy in Object.FindObjectsByType<ChargerEnemy>(FindObjectsSortMode.None)) enemies.Add(enemy.transform);

            int count = Mathf.Min(enemies.Count, level.enemySpawnPoints.Length);
            for (int i = 0; i < count; i++)
                enemies[i].position = new Vector3(level.enemySpawnPoints[i].x, level.enemySpawnPoints[i].y, enemies[i].position.z);
        }
    }
}
