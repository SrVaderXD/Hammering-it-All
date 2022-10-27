using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    PlayerInventory playerInventory;
    IngotProcessor ingotProcessor;
    MeltedIngotProcessor meltedIngotProcessor;

    void Start()
    {
        playerInventory = GetComponent<PlayerInventory>();
    }
    
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Anvil"))
        {
            meltedIngotProcessor = col.gameObject.transform.parent.GetComponent<MeltedIngotProcessor>();
            meltedIngotProcessor.VaildateHeldItem(playerInventory);
        }
        else if (col.gameObject.CompareTag("Furnace1"))
        {
            Debug.Log("Open Furnace1 Menu");
            ingotProcessor = col.gameObject.transform.parent.GetComponent<IngotProcessor>();
            ingotProcessor.ValidateInputInFurnace(playerInventory);
            playerInventory.PickItemFromFurnace(ingotProcessor);
        }
        else if (col.gameObject.CompareTag("Furnace2"))
        {
            Debug.Log("Open Furnace2 Menu");
            ingotProcessor = col.gameObject.transform.parent.GetComponent<IngotProcessor>();
            ingotProcessor.ValidateInputInFurnace(playerInventory);
            playerInventory.PickItemFromFurnace(ingotProcessor);
        }
        else if (col.gameObject.CompareTag("SmithingTable"))
        {
            Debug.Log("Open SmithingTable Menu");
        }
        else if (col.gameObject.CompareTag("MiscChest"))
        {
            Debug.Log("Open MiscChest Menu");
        }
        else if (col.gameObject.CompareTag("IngotPile"))
        {
            Debug.Log("Open IngotPile Menu");
            playerInventory.PickItemFromStorage();
        }
    }
}
