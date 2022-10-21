using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    IngotPileMockedInventory ingotPileInventory;
    public Item heldItem;

    void Awake()
    {
        ingotPileInventory = FindObjectOfType<IngotPileMockedInventory>();
    }

    public void PickItem()
    {
        if (heldItem == null)
        {
            Instantiate(itemPrefab, transform);
            heldItem = this.GetComponentInChildren<Item>();
            heldItem.SetItemName(ingotPileInventory.ingots[0].itemName);
            heldItem.SetItemType(ingotPileInventory.ingots[0].type);
            heldItem.SetItemSprite(ingotPileInventory.ingots[0].itemSprite);
            heldItem.SetItemCost(ingotPileInventory.ingots[0].cost);
            heldItem.SetItemProfit(ingotPileInventory.ingots[0].profit);
            heldItem.SetItemHardness(ingotPileInventory.ingots[0].hardness);
            heldItem.SetIsMelted(ingotPileInventory.ingots[0].isMelted);
            heldItem.SetItemQuality(ingotPileInventory.ingots[0].quality);
            heldItem.ChangeSprite();
        }
    }

    public void DestroyChildren()
    {
        Destroy(transform.GetChild(0).gameObject);
    }
}
