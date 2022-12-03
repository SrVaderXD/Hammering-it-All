using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] GameObject materialPrefab;
    [SerializeField] GameObject itemPrefab;
    [SerializeField] GameObject swordPrefab;
    public Item heldItem;
    public Sword heldSword;
    public Inventory inventory;

    void Awake()
    {
        inventory = FindObjectOfType<Inventory>();
        // ingotPileInventory = FindObjectOfType<IngotPileMockedInventory>();
    }

    public void PickItemFromStorage(List<ItemSO> storageInventory, int itemIndex)
    {
        if (heldItem == null && heldSword == null)
        {
            Instantiate(materialPrefab, transform);
            heldItem = this.GetComponentInChildren<Item>();
            heldItem.SetItemName(storageInventory[itemIndex].itemName);
            heldItem.SetItemType(storageInventory[itemIndex].type);
            heldItem.SetItemSprite(storageInventory[itemIndex].itemSprite);
            heldItem.SetItemCost(storageInventory[itemIndex].cost);
            heldItem.SetItemProfit(storageInventory[itemIndex].profit);
            heldItem.SetItemHardness(storageInventory[itemIndex].hardness);
            heldItem.SetIsMelted(storageInventory[itemIndex].isMelted);
            heldItem.SetItemQuality(storageInventory[itemIndex].quality);
            heldItem.SetItemMeltingTime(storageInventory[itemIndex].meltingTime);
            heldItem.ChangeSprite();

            inventory.AddExpenses(heldItem.GetItemCost());
        }
    }

    public void PickItemFromFurnace(IngotProcessor ingotProcessor)
    {
        if (heldItem == null)
        {
            ingotProcessor.ChangeOrderInLayer("ItemBlade");
            Transform child = ingotProcessor.transform.GetChild(2);
            child.SetParent(this.transform);
            child.transform.parent = this.transform;
            child.transform.localPosition = new Vector3(-0.01f, -0.04f, 0);
            heldItem = GetComponentInChildren<Item>();
            ingotProcessor.SetItemIsPickable(false);
            ingotProcessor.SetIsBusy(false);
            ingotProcessor.ChangeSpriteBack();
            ingotProcessor.ResetFurnaceInventory();
        }

        else if (heldItem.GetItemType() == "Misc")
            return;

        else
        {
            Debug.Log("It doesn't goes there or it's not ready yet!");
        }
    }

    public void PickSword(string swordName, float swordPrice, Sprite hilt, Sprite blade)
    {
        if (heldItem == null && heldSword == null)
        {
            Instantiate(swordPrefab, transform);
            heldSword = this.GetComponentInChildren<Sword>();
            heldSword.SetSwordName(swordName);
            heldSword.SetSwordPrice(swordPrice);
            heldSword.SetSprites(hilt, blade);
            heldSword.ChangeSprites();
        }
    }

    public void DestroyChildren()
    {
        Destroy(transform.GetChild(0).gameObject);
        heldItem = null;
        heldSword = null;
    }

    public void DisableIngotSprite()
    {
        SpriteRenderer spriteRenderer = this.transform.GetChild(0).GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
    }

    public void ActivateIngotSprite()
    {
        SpriteRenderer spriteRenderer = this.transform.GetChild(0).GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = true;
    }
}