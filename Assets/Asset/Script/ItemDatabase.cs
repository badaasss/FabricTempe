using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game/Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemData> items = new List<ItemData>();

    public ItemData Get(ItemType type) =>
        items.FirstOrDefault(item => item != null && item.itemType == type);

    public IReadOnlyList<ItemData> GetAll() => items;
}
