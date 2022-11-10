using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeltedIngotProcessor : MonoBehaviour
{
    PowerBarMiniGame powerBarMiniGame;
    BladeData bladeData;

    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
    }

    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && playerInventory.heldSword == null)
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
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.StartMiniGame();
        powerBarMiniGame.SetInMiniGame(true);
        bladeData = GetComponent<BladeData>();
        playerInventory.heldItem.SetItemSprite(bladeData.GetSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(bladeData.GetBladeName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Blade");
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
    }
}
