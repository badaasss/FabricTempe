using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataBaru", menuName = "Game/Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public ItemCategory category;
    public string displayName;
    [TextArea(3, 6)] public string description;
    public Sprite icon;
    [Min(0)] public int defaultSellPrice;
}
