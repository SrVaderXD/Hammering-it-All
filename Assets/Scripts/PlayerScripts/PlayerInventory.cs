using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    IngotPileMockedInventory ingotPileInventory;
    public Item heldItem;
    public Inventory inventory = new Inventory();

    void Awake()
    {      
        ingotPileInventory = FindObjectOfType<IngotPileMockedInventory>();
    }

    public void PickItemFromStorage()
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
            
            inventory.addExpenses(heldItem.GetItemCost());
        } else {
            inventory.removeExpenses(heldItem.GetItemCost());
            DestroyChildren();
        }
    }

    public void PickItemFromFurnace(IngotProcessor ingotProcessor) 
    //TODO: tocar no forno quando estiver pronto para pegar, 
        //talvez colocar uma hitbox que fica ativa quando isPickable = true
    {
        if (heldItem == null && ingotProcessor.GetItemIsPickable())
        {
            ingotProcessor.ChangeOrderInLayer("Item");
            Transform child = ingotProcessor.transform.GetChild(2);
            child.SetParent(this.transform);
            child.transform.parent = this.transform;
            child.transform.localPosition = new Vector3(0f, -0.35f, 0);
            heldItem = GetComponentInChildren<Item>();
            ingotProcessor.SetItemIsPickable(false);
            ingotProcessor.SetIsBusy(false);
            ingotProcessor.ChangeSpriteBack();
            ingotProcessor.ResetFurnaceInventory();
        }

        else
        {
            Debug.Log("I am holding something or it's not ready yet!");
        }
    }

    public void DestroyChildren()
    {
        Destroy(transform.GetChild(0).gameObject);
    }
}
