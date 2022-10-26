using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngotProcessor : MonoBehaviour
{
    FurnaceState furnaceState;
    Item inFurnace;
    bool isBusy;
    SpriteRenderer spriteRenderer;
    [SerializeField] bool itemIsPickable;
    [SerializeField] Sprite furnaceSprite;
    [SerializeField] Sprite furnaceIsReadyToPick;
    [SerializeField] Sprite meltedIngot;

    void Awake()
    {
        furnaceState = GetComponent<FurnaceState>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    //GETTERS
    public bool GetIsBusy()
    {
        return isBusy;
    }

    public bool GetItemIsPickable()
    {
        return itemIsPickable;
    }

    //SETTERS
    public void SetIsBusy(bool isBusy)
    {
        this.isBusy = isBusy;
    }

    public void SetItemIsPickable(bool itemIsPickable)
    {
        this.itemIsPickable = itemIsPickable;
    }

    public void ResetFurnaceInventory()
    {
        inFurnace = null;
    }

    public void ValidateInputInFurnace(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem != null && !furnaceState.GetIsBroken() 
                                                    && !playerInventory.heldItem.GetIsMelted())
        {
            if (playerInventory.heldItem.GetItemType() == "ingot" && !isBusy)
            {
                Debug.Log("Ingot Placed in the furnace.");
                isBusy = true;
                PlaceIngotInFurnace(playerInventory);
                playerInventory.heldItem = null;
            }

            else if (playerInventory.heldItem.GetItemType() == "misc" && !isBusy)
            {
                Debug.Log("I have lost money ;D");
            }

            else
            {
                Debug.Log("Can't put it in there!");
            }
        }

        else
        {
            Debug.Log("Furnace is broken or i am empty handed");
        }
    }

    void PlaceIngotInFurnace(PlayerInventory playerInventory)
    {
        Transform child = playerInventory.transform.GetChild(0);
        child.SetParent(this.transform);
        inFurnace = GetComponentInChildren<Item>();
        child.transform.parent = this.transform;
        child.localPosition = Vector3.zero;
        ChangeOrderInLayer("Back");
        MeltIngot(); //TODO: timer to melt
    }

    void MeltIngot()
    {
        spriteRenderer.sprite = furnaceIsReadyToPick;
        inFurnace.SetItemSprite(meltedIngot);
        inFurnace.ChangeSprite();
        SetItemIsPickable(true);
    }

    public void ChangeSpriteBack()
    {
        spriteRenderer.sprite = furnaceSprite;
    }

    public void ChangeOrderInLayer(string newLayer)
    {
        SpriteRenderer childSpriteRenderer;
        childSpriteRenderer = transform.GetChild(2).GetComponent<SpriteRenderer>();
        childSpriteRenderer.sortingLayerName = newLayer;
    }
}
