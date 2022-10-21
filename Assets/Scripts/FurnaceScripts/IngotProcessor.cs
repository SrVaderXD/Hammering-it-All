using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngotProcessor : MonoBehaviour
{
    FurnaceState furnaceState;

    void Awake()
    {
        furnaceState = GetComponent<FurnaceState>();
    }

    public void CheckPlayerItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && !furnaceState.GetIsBroken())
        {
            if (playerInventory.heldItem.GetItemType() == "ingot")
            {
                Debug.Log("Ingot Placed in the furnace.");
                playerInventory.heldItem = null;
                playerInventory.DestroyChildren();
            }

            else if (playerInventory.heldItem.GetItemType() == "misc")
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
}
