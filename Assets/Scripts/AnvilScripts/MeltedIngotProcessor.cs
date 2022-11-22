using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeltedIngotProcessor : MonoBehaviour
{
    ItemsData bladeData;

    void Start()
    {
        bladeData = FindObjectOfType<ItemsData>();
    }

    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null)
        {
            if (playerInventory.heldItem.GetIsMelted())
            {
                StartHammering(playerInventory);
            }

            else
            {
                Debug.Log("This is not melted, or it doesnt goes there!!");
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
        playerInventory.heldItem.SetItemSprite(bladeData.GetBladeSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(bladeData.SetBladeName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Blade");
        playerInventory.heldItem.SetItemQuality(1f);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
    }
}