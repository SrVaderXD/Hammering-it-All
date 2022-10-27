using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    [SerializeField] string itemName;
    [SerializeField] string type;
    [SerializeField] Sprite itemSprite;
    [SerializeField] float cost;
    [SerializeField] float profit;
    [SerializeField] int hardness;
    [SerializeField] bool isMelted;
    [SerializeField] float quality;

    //GETTERS
    public string GetItemName()
    {
        return itemName;
    }

    public string GetItemType()
    {
        return type;
    }

    public Sprite GetItemSprite()
    {
        return itemSprite;
    }

    public float GetItemCost()
    {
        return cost;
    }

    public float GetItemProfit()
    {
        return profit;
    }

    public int GetItemHardness()
    {
        return hardness;
    }

    public bool GetIsMelted()
    {
        return isMelted;
    }

    public float GetItemQuality()
    {
        return quality;
    }

    //SETTERS
    public void SetItemName(string itemName)
    {
        this.itemName = itemName;
    }

    public void SetItemType(string type)
    {
        this.type = type;
    }

    public void SetItemSprite(Sprite itemSprite)
    {
        this.itemSprite = itemSprite;
    }

    public void SetItemCost(float cost)
    {
        this.cost = cost;
    }

    public void SetItemProfit(float profit)
    {
        this.profit = profit;
    }

    public void SetItemHardness(int hardness)
    {
        this.hardness = hardness;
    }

    public void SetIsMelted(bool isMelted)
    {
        this.isMelted = isMelted;
    }

    public void SetItemQuality(float quality)
    {
        this.quality = quality;
    }

    public void ChangeSprite()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemSprite;
    }
}

    public enum ItemType {
        Ingot,
    }    
        Sword,
        Grip,
        Blade,
        Misc,
    public enum ItemName {
        bronzeIngot,
        ironIngot,
        goldIngot,
        woodMisc,
    }
    public ItemName itemName;
    public ItemType itemType;
    public float profit;
    public float cost;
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
        }
            case ItemName.woodMisc:     return ItemAssets.Instance.woodMiscSprite;
    }