using UniryEngine;


abstract class Item : MonoBehaviour
{
    public string itemName;
    public Sprite itemIcon;

    public string type; // e.g., "Weapon", "Potion", etc.

    public abstract void Use();
    
}