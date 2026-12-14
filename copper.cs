using UnityEngine;
using ItemSystem;
namespace ItemSystem
{
    class Copper : Item
    {
        public Copper(string name, Sprite icon, string rarity)
        {
            this.itemName = name;
            this.itemIcon = icon;
            this.type = "Copper";
            this.rarity = rarity;
        }

        public override void Use()
        {
            
        }
    }
}

