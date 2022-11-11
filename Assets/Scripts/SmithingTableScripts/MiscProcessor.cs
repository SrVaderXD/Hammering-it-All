using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiscProcessor : MonoBehaviour
{
    HiltData hiltData;
    PowerBarMiniGame powerBarMiniGame;
    PlayerInventory playerInventory;

    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
        playerInventory = FindObjectOfType<PlayerInventory>();
    }
    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && playerInventory.heldSword == null)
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
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.SetInMiniGame(true);
        powerBarMiniGame.StartMiniGame(playerInventory.heldItem.GetItemHardness(), "Smithing Table");
    }

    public void CreateHilt(float averageQuality)
    {
        hiltData = GetComponent<HiltData>();
        playerInventory.heldItem.SetItemSprite(hiltData.GetSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(hiltData.GetHiltName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Hilt");
        playerInventory.heldItem.SetItemQuality(averageQuality);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
    }
}