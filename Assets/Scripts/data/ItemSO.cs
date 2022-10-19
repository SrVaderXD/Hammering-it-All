using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/IngotItem")]
public class ItemSO : ScriptableObject 
{
    public string itemName;
    public string type;
    public Sprite itemSprite;
    public float cost;
    public float profit;
    public int hardness;
    public bool isMelted;
    public float quality;

    public int Count { get {
        return 
            FindObjectOfType<FakeIngotInventory>()._Inventory.FindAll(
                x => x.name == this.name).Count;
        }
    }
}