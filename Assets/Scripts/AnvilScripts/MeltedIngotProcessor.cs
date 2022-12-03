using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeltedIngotProcessor : MonoBehaviour
{
    PowerBarMiniGame powerBarMiniGame;
    ItemsData bladeData;
    PlayerInventory playerInventory;
    PlayerAnimation playerAnimation;
    Transform item;

    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
        playerInventory = FindObjectOfType<PlayerInventory>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
        bladeData = FindObjectOfType<ItemsData>();
    }

    public void VaildateHeldItem(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && playerInventory.heldSword == null)
        {
            if (playerInventory.heldItem.GetIsMelted())
            {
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
        playerAnimation.ActivateHammering();
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.SetInMiniGame(true);
        powerBarMiniGame.StartMiniGame(playerInventory.heldItem.GetItemHardness(), "Anvil");
        DisableSprites();
    }

    public void CreateBlade(float averageQuality)
    {
        playerInventory.heldItem.SetItemSprite(bladeData.GetBladeSprite(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.ChangeSprite();
        playerInventory.heldItem.SetItemName(bladeData.SetBladeName(playerInventory.heldItem.GetItemName()));
        playerInventory.heldItem.SetItemType("Blade");
        playerInventory.heldItem.SetItemQuality(averageQuality);
        playerInventory.heldItem.SetItemProfit
        (
            playerInventory.heldItem.GetItemProfit() * playerInventory.heldItem.GetItemQuality()
        );
        playerInventory.heldItem.SetIsMelted(false);
        playerAnimation.DeactivateHammering();
        ActivateSprites();
    }

    void DisableSprites()
    {
        SpriteRenderer spriteRenderer = this.GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
        playerInventory.DisableIngotSprite();
    }

    void ActivateSprites()
    {
        SpriteRenderer spriteRenderer = this.GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = true;
        playerInventory.ActivateIngotSprite();
    }
}