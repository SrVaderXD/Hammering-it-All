using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngotProcessor : MonoBehaviour
{
    FurnaceState furnaceState;
    Item inFurnace;
    bool isBusy;

    void Awake()
    {
        furnaceState = GetComponent<FurnaceState>();
    }

    public void CheckPlayerItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && !furnaceState.GetIsBroken())
        {
            if (playerInventory.heldItem.GetItemType() == "ingot" && !isBusy)
            {
                Debug.Log("Ingot Placed in the furnace.");
                isBusy = true;
                GetIngot(playerInventory);
                playerInventory.heldItem = null;
            }

            else if (playerInventory.heldItem.GetItemType() == "misc" && !isBusy)
            {
                Debug.Log("Lost money ;D");
            }

            else
            {
                Debug.Log("Can't put it in there!");
            }
        }

        else
        {
            Debug.Log("Furnace is broken or empty handed");
        }
    }

    void GetIngot(PlayerInventory playerInventory)
    {
        Transform child = playerInventory.transform.GetChild(0);
        child.SetParent(this.transform);
        child.transform.position = Vector3.zero;
        inFurnace = GetComponentInChildren<Item>();
    }
}
