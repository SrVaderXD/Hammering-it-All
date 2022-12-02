using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiscProcessor : MonoBehaviour
{
    ItemsData hiltData;
    PowerBarMiniGame powerBarMiniGame;
    PlayerInventory playerInventory;
    PlayerAnimation playerAnimation;

    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
        playerInventory = FindObjectOfType<PlayerInventory>();
        hiltData = FindObjectOfType<ItemsData>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
    }

    public void VaildateHeldItem()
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
        playerAnimation.ActivateTableHammering();
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.SetInMiniGame(true);
        powerBarMiniGame.StartMiniGame(playerInventory.heldItem.GetItemHardness(), "Smithing Table");
    }

    public void CreateHilt(float averageQuality)
    {
        playerInventory.heldItem.SetItemSprite(hiltData.GetHiltSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(hiltData.SetHiltName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Hilt");
        playerInventory.heldItem.SetItemQuality(averageQuality);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
        playerAnimation.DeactivateTableHammering();
    }
}