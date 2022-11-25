using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeltedIngotProcessor : MonoBehaviour
{
    PowerBarMiniGame powerBarMiniGame;
    BladeData bladeData;
    PlayerInventory playerInventory;
    PlayerAnimation playerAnimation;
    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
        playerInventory = FindObjectOfType<PlayerInventory>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
    }

    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && playerInventory.heldSword == null)
        {
            if (playerInventory.heldItem.GetIsMelted())
            {
                playerAnimation.Hammering(true);
                StartHammering();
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

    void StartHammering()
    {
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.SetInMiniGame(true);
        powerBarMiniGame.StartMiniGame(playerInventory.heldItem.GetItemHardness(), "Anvil");
    }

    public void CreateBlade(float averageQuality)
    {
        bladeData = GetComponent<BladeData>();
        playerInventory.heldItem.SetItemSprite(bladeData.GetSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(bladeData.GetBladeName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Blade");
        playerInventory.heldItem.SetItemQuality(averageQuality);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
    }
}
