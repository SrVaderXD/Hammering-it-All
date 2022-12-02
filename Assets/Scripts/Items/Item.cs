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
    [SerializeField] float meltingTime;

    public enum ItemType
    {
        Ingot,
        Sword,
        Hilt,
        Blade,
        Misc,
    }

    public enum ItemName
    {
        bronzeIngot,
        ironIngot,
        goldIngot,
        woodMisc,
    }

    // public Sprite GetSprite()
    // {
    //     switch (itemName)
    //     {
    //         default:
    //         case "bronzeIngot": return ItemAssets.Instance.bronzeIngotSprite;
    //         case "ironIngot": return ItemAssets.Instance.ironIngotSprite;
    //         case "goldIngot": return ItemAssets.Instance.goldIngotSprite;
    //         case "woodMisc": return ItemAssets.Instance.woodMiscSprite;
    //     }
    // }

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

    public float GetItemMeltingTime()
    {
        return meltingTime;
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

    public void SetItemMeltingTime(float meltingTime)
    {
        this.meltingTime = meltingTime;
    }

    public void ChangeSprite()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemSprite;
    }

    public void ChangeOrderInLayer(string newLayer)
    {
        spriteRenderer.sortingLayerName = newLayer;

    }
}

