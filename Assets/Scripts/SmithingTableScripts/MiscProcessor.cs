using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiscProcessor : MonoBehaviour
{
    ItemsData hiltData;

    void Start()
    {
        hiltData = FindObjectOfType<ItemsData>();
    }

    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null)
        {
            if (playerInventory.heldItem.GetItemType() == "Misc")
            {
                StartHammering(playerInventory);
            }

            else
            {
                Debug.Log("This doesn't goes there!!");
            }
        }

        else
        {
            Debug.Log("I'm empty handed!!");
        }
    }

    void StartHammering(PlayerInventory playerInventory)
    {
        //TODO:mini game
        playerInventory.heldItem.SetItemSprite(hiltData.GetHiltSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(hiltData.SetHiltName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Hilt");
        playerInventory.heldItem.SetItemQuality(1f);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
    }
}