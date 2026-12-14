using UniryEngine;
using ItemSystem;

namespace ItemSystem
{
    class Weapon : Item
{
    public Weapon(string name, Sprite icon, int damage, float range)
    {
        this.itemName = name;
        this.itemIcon = icon;
        this.type = "Weapon";
        this.damage = damage;
        this.range = range;
    }
    public int damage;
    public float range;

    public override void Use()
    {
        // Implement weapon usage logic here
        Debug.Log($"Using weapon: {itemName} with damage: {damage} and range: {range}");
    }
}
}
