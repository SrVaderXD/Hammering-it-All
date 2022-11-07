using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssemblerMocked : MonoBehaviour
{
    Item blade;
    Item hilt;

    public void ValidateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null)
        {
            PlaceItemOnTable(playerInventory);
        }

        else
        {
            Debug.Log("I'm empty handed!");
        }
    }

    void PlaceItemOnTable(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem.GetItemType() == "Blade" && blade == null)
        {
            Transform child = playerInventory.transform.GetChild(0);
            child.SetParent(this.transform);
            child.name = "Blade";
            child.transform.parent = this.transform;
            child.localPosition = new Vector3(0.75f, 0f, 0f);
            blade = this.transform.Find("Blade").GetComponent<Item>();
            playerInventory.heldItem = null;
            blade.ChangeOrderInLayer("Item");
        }

        else if (playerInventory.heldItem.GetItemType() == "Hilt" && hilt == null)
        {
            Transform child = playerInventory.transform.GetChild(0);
            child.SetParent(this.transform);
            child.name = "Hilt";
            child.transform.parent = this.transform;
            child.localPosition = Vector3.zero;
            hilt = this.transform.Find("Hilt").GetComponent<Item>();
            playerInventory.heldItem = null;
            hilt.ChangeOrderInLayer("Item");
        }

        else
            Debug.Log("Wrong item or it's occupied");
    }

    public void AssembleItems(PlayerInventory playerInventory)
    {
        //TODO: mini game
        string swordName = blade.GetItemName() + " " + hilt.GetItemName() + " " + "Sword";
        float swordPrice = blade.GetItemProfit() + hilt.GetItemProfit();
        Sprite bladeSprite = blade.GetItemSprite();
        Sprite hiltSprite = hilt.GetItemSprite();
        playerInventory.PickSword(swordName, swordPrice, hiltSprite, bladeSprite);
        CleanTable();
    }

    public bool CheckIfTableIsFull()
    {
        if (blade != null && hilt != null)
            return true;

        return false;
    }

    void DestroyHilt()
    {
        Destroy(transform.Find("Hilt").gameObject);
        hilt = null;
    }

    void DestroyBlade()
    {
        Destroy(transform.Find("Blade").gameObject);
        blade = null;
    }

    public void CleanTable()
    {
        DestroyHilt();
        DestroyBlade();
    }
}
