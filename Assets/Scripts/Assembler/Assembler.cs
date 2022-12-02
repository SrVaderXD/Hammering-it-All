using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Assembler : MonoBehaviour
{
    Item blade;
    Item hilt;
    PowerBarMiniGame powerBarMiniGame;
    PlayerInventory playerInventory;
    PlayerAnimation playerAnimation;

    void Start()
    {
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
        playerInventory = FindObjectOfType<PlayerInventory>();
        playerAnimation = FindObjectOfType<PlayerAnimation>();
    }

    public void ValidateHeldItem()
    {
        if (playerInventory.heldItem != null)
        {
            PlaceItemOnTable();
        }

        else
        {
            Debug.Log("I'm empty handed!");
        }
    }

    void PlaceItemOnTable()
    {
        if (playerInventory.heldItem.GetItemType() == "Blade" && blade == null)
        {
            Transform child = playerInventory.transform.GetChild(0);
            child.SetParent(this.transform);
            child.name = "Blade";
            child.transform.parent = this.transform;
            child.localPosition = new Vector3(0.05f, 0.05f, 0f);
            blade = this.transform.Find("Blade").GetComponent<Item>();
            playerInventory.heldItem = null;
            blade.ChangeOrderInLayer("ItemBlade");
        }

        else if (playerInventory.heldItem.GetItemType() == "Hilt" && hilt == null)
        {
            Transform child = playerInventory.transform.GetChild(0);
            child.SetParent(this.transform);
            child.name = "Hilt";
            child.transform.parent = this.transform;
            child.localPosition = new Vector3(-0.1f, 0.05f, 0f);
            hilt = this.transform.Find("Hilt").GetComponent<Item>();
            playerInventory.heldItem = null;
            hilt.ChangeOrderInLayer("Hilt");
        }

        else
            Debug.Log("Wrong item or it's occupied");
    }

    public void StartHammering()
    {
        playerAnimation.ActivateTableHammering();
        powerBarMiniGame.gameObject.SetActive(true);
        powerBarMiniGame.SetInMiniGame(true);
        powerBarMiniGame.StartMiniGame(1, "Assembler");
    }

    public void AssembleItems(float assembleQuality)
    {
        string swordName = BladeNameToHash(blade.GetItemName()) + HiltNameToHash(hilt.GetItemName());
        float swordPrice = blade.GetItemProfit() + hilt.GetItemProfit();
        float newPrice = swordPrice - (swordPrice * (1 - assembleQuality));
        newPrice = Mathf.Round(newPrice);
        Sprite bladeSprite = blade.GetItemSprite();
        Sprite hiltSprite = hilt.GetItemSprite();
        playerInventory.PickSword(swordName, newPrice, hiltSprite, bladeSprite);
        CleanTable();
        playerAnimation.DeactivateTableHammering();
    }

    public bool CheckIfTableIsFull()
    {
        if (blade != null && hilt != null)
            if (playerInventory.heldItem == null && playerInventory.heldSword == null)
                return true;

            else
                return false;

        return false;
    }

    void DestroyHilt()
    {
        Destroy(transform.Find("Hilt").gameObject);
        hilt = null;
    }

    void DestroyBlade()
    {
        Destroy(transform.Find("Blade").gameObject);
        blade = null;
    }

    public void CleanTable()
    {
        DestroyHilt();
        DestroyBlade();
    }

    string BladeNameToHash(string bladeName)
    {
        switch (bladeName)
        {
            case "Bronze Blade":
                return "1";

            case "Iron Blade":
                return "9";

            case "Gold Blade":
                return "5";

            default:
                return "";
        }
    }

    string HiltNameToHash(string hiltName)
    {
        switch (hiltName)
        {
            case "Wood Hilt":
                return "8";

            case "Leather Hilt":
                return "10";

            case "Metal Hilt":
                return "26";

            default:
                return "";
        }
    }
}