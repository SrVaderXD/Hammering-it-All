using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    public Item inventory;

    public void PickItem()
    {
        if (inventory == null)
        {
            ChangeHoldingItemSprite();
        }
    }

    void ChangeHoldingItemSprite()
    {
        spriteRenderer = this.transform.Find("Item").GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = inventory.itemSprite;
    }
}
