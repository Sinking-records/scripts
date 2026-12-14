using UnityEngine;
namespace ItemSystem
{
    public class Inventory : MonoBehaviour
    {
        private Dictionary<Item, int> itemDictionary;
        
        [SerializeField]
        private int InventorySize = 20; // Maximum number of items in the inventory

        void Start()
        {
            itemDictionary = new Dictionary<Item, int>();
        }

        public void AddItem(Item item)
        {
            if (item.type == null)
            {
                Debug.LogError("Item type is null. Cannot add item to inventory.");
                return;
            } else if (itemDictionary.Count >= InventorySize)
            {
                Debug.LogError("Inventory is full. Cannot add item.");
                return;
            } else if (item.type == "Weapon" && itemDictionary.ContainsKey(item))
            {
                Debug.LogError("Cannot add duplicate weapon to inventory.");
                return;
            } 
            itemDictionary[item] = itemDictionary.ContainsKey(item) ? itemDictionary[item] + 1 : 1;
        }

        public void RemoveItem(Item item)
        {
            if (itemDictionary.ContainsKey(item))
            {
                itemDictionary[item]--;
                if (itemDictionary[item] <= 0)
                {
                    itemDictionary.Remove(item);
                }
            }
        }
    }
}