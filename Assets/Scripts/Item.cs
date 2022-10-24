using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item 
{
    public enum ItemType {
        Ingot,
        Misc,
        Blade,
        Grip,
        Sword,
    }    
    
    public enum ItemName {
        bronzeIngot,
        ironIngot,
        goldIngot,
        woodMisc,
    }

    public ItemName itemName;
    public ItemType itemType;
    public float cost;
    public float profit;
    public int hardness;
    public bool isMelted;
    public float quality;
  
    public Sprite GetSprite()
    {
        switch (itemName)
        {
            default:
            case ItemName.bronzeIngot:  return ItemAssets.Instance.bronzeIngotSprite;
            case ItemName.ironIngot:    return ItemAssets.Instance.ironIngotSprite;
            case ItemName.goldIngot:    return ItemAssets.Instance.goldIngotSprite;
            case ItemName.woodMisc:     return ItemAssets.Instance.woodMiscSprite;
        }
    }
}
