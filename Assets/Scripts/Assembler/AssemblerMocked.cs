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
            blade = GetComponentInChildren<Item>();
            child.transform.parent = this.transform;
            child.localPosition = new Vector3(0.75f, 0f, 0f);
            playerInventory.heldItem = null;
            blade.ChangeOrderInLayer("Item");
        }

        else if (playerInventory.heldItem.GetItemType() == "Hilt" && hilt == null)
        {
            Transform child = playerInventory.transform.GetChild(0);
            child.SetParent(this.transform);
            hilt = GetComponentInChildren<Item>();
            child.transform.parent = this.transform;
            child.localPosition = Vector3.zero;
            playerInventory.heldItem = null;
            hilt.ChangeOrderInLayer("Item");
        }

        else
            Debug.Log("Wrong item or it's occupied");
    }

    public void DestroyHilt()
    {
        Destroy(transform.Find("Item").gameObject);
        hilt = null;
    }

        public void DestroyBlade()
    {
        Destroy(transform.GetChild(2).gameObject);
        blade = null;
    }
}
