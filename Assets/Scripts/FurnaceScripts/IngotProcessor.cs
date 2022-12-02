using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngotProcessor : MonoBehaviour
{
    FurnaceState furnaceState;
    Item inFurnace;
    bool isBusy;
    SpriteRenderer spriteRenderer;
    bool itemIsPickable;
    [SerializeField] Sprite furnaceSprite;
    [SerializeField] Sprite meltedIngot;
    [SerializeField] Animator animator;

    void Awake()
    {
        furnaceState = GetComponent<FurnaceState>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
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

    public void ValidateHeldItem(PlayerInventory playerInventory)
    {
        if (!isBusy && !furnaceState.GetIsBroken())
        {
            if (playerInventory.heldItem != null && !playerInventory.heldItem.GetIsMelted())
            {
                if (playerInventory.heldItem.GetItemType() == "Ingot" && !isBusy)
                {
                    Debug.Log("Ingot Placed in the furnace.");
                    furnaceAnimation(true);
                    isBusy = true;
                    PlaceIngotInFurnace(playerInventory);
                    playerInventory.heldItem = null;
                }

                else if (playerInventory.heldItem.GetItemType() == "Misc" && !isBusy)
                {
                    playerInventory.DestroyChildren();
                }

                else
                {
                    Debug.Log("Can't put it in there!");
                }
            }

            else
                Debug.Log("i'm empty handed or its not the right place");
        }

        else
        {
            Debug.Log("Furnace is broken or its busy");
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
        StartCoroutine(WaitMeltTiming(inFurnace.GetItemMeltingTime()));
    }

    void MeltIngot()
    {
        inFurnace.SetItemSprite(meltedIngot);
        inFurnace.ChangeSprite();
        inFurnace.SetIsMelted(true);
        SetItemIsPickable(true);
        ChangeOrderInLayer("ItemBlade");
        furnaceAnimation(false);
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
        Transform child = this.transform.GetChild(2);
        child.transform.parent = this.transform;
        child.transform.localPosition = new Vector3(0f, -0.07f, 0);
    }

    IEnumerator WaitMeltTiming(float meltingTime)
    {
        yield return new WaitForSeconds(meltingTime);
        MeltIngot();
    }

    private void furnaceAnimation(bool state)
    {
        this.animator.SetBool("Level1_On", state);
    }
}