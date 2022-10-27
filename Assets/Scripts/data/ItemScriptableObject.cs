using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Item")]
public class ItemScriptableObject : ScriptableObject 
{
    public string itemName;
    public ItemType type;
    public Sprite itemSprite;
    public float cost;
    public float profit;
    public int hardness;
    public bool isMelted;
    public float quality;

    public enum ItemType {
        ingot,
        blade,
        grip,
        sword,
    }
}