using UnityEngine;

[CreateAssetMenu(fileName = "ItemStats", menuName = "Moss and Moon/Item Stats")]
public class ItemStatsData : ScriptableObject
{
    [Min(1)] public int coinValue = 1;
}
