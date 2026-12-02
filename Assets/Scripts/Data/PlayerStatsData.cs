using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Moss and Moon/Player Stats")]
public class PlayerStatsData : ScriptableObject
{
    [Min(0f)] public float movementSpeed = 5.5f;
    [Min(0.1f)] public float jumpHeight = 2.5f;
    [Min(1)] public int maxHealth = 3;
}
