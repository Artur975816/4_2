using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Moss and Moon/Enemy Stats")]
public class EnemyStatsData : ScriptableObject
{
    [Min(0f)] public float patrolSpeed = 1.5f;
    [Min(0f)] public float chaseSpeed = 3f;
    [Min(0f)] public float visionRange = 6f;
    [Min(1)] public int damage = 1;
    [Min(1)] public int bossMaxHealth = 12;
}
