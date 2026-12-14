using UniryEngine;
using ItemSystem;

namespace ItemSystem
{
    class Shovel : Item {
        public Shovel(string name, Sprite icon, float range, float power)
        {
            this.itemName = name;
            this.itemIcon = icon;
            this.type = "Shovel";
            this.range = range;
            this.power = power;
        }

        public override void Use()
        {
            // Implement shovel usage logic here
            Debug.Log($"Using shovel: {itemName} with range: {range} and power: {power}");
        }
    }
}