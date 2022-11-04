using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    PlayerInventory playerInventory;
    IngotProcessor ingotProcessor;
    MeltedIngotProcessor meltedIngotProcessor;
    MiscProcessor miscProcessor;
    IngotPileMockedInventory ingotPileInventory;
    MiscChestMockedInventory miscChestMockedInventory;
    AssemblerMocked assemblerMocked;
    DeliverOrder deliverOrder;
    bool furnace1StillColliding;
    bool furnace2StillColliding;
    bool assemblerStillColliding;


    void Start()
    {
        playerInventory = GetComponent<PlayerInventory>();
        ingotPileInventory = FindObjectOfType<IngotPileMockedInventory>();
        miscChestMockedInventory = FindObjectOfType<MiscChestMockedInventory>();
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
            ingotProcessor = col.gameObject.transform.parent.GetComponent<IngotProcessor>();
            ingotProcessor.ValidateHeldItem(playerInventory);
            if (ingotProcessor.GetItemIsPickable())
                playerInventory.PickItemFromFurnace(ingotProcessor);
        }

        else if (col.gameObject.CompareTag("Furnace2"))
        {
            ingotProcessor = col.gameObject.transform.parent.GetComponent<IngotProcessor>();
            ingotProcessor.ValidateHeldItem(playerInventory);
            if (ingotProcessor.GetItemIsPickable())
                playerInventory.PickItemFromFurnace(ingotProcessor);
        }

        else if (col.gameObject.CompareTag("SmithingTable"))
        {
            miscProcessor = col.gameObject.transform.parent.GetComponent<MiscProcessor>();
            miscProcessor.VaildateHeldItem(playerInventory);
        }

        else if (col.gameObject.CompareTag("MiscChest"))
        {
            Debug.Log("Open MiscChest Menu");
            playerInventory.PickItemFromStorage(miscChestMockedInventory.miscMaterials, 0);
        }

        else if (col.gameObject.CompareTag("IngotPile"))
        {
            Debug.Log("Open IngotPile Menu");
            playerInventory.PickItemFromStorage(ingotPileInventory.ingots, 0);
        }

        else if (col.gameObject.CompareTag("Assembler"))
        {
            Debug.Log("Open Assembler Menu");
            assemblerMocked = col.gameObject.transform.parent.GetComponent<AssemblerMocked>();
            assemblerMocked.ValidateHeldItem(playerInventory);
        }

        else if (col.gameObject.CompareTag("DeliverPoint"))
        {
            deliverOrder = col.gameObject.transform.parent.GetComponent<DeliverOrder>();
            deliverOrder.Deliver(playerInventory);
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Furnace1"))
            furnace1StillColliding = true;

        else if (col.gameObject.CompareTag("Furnace2"))
            furnace2StillColliding = true;

        else if (col.gameObject.CompareTag("Assembler"))
            assemblerStillColliding = true;

        else
        {
            furnace1StillColliding = false;
            furnace2StillColliding = false;
            assemblerStillColliding = false;
        }
    }

    public bool GetFurnace1StillColliding()
    {
        return furnace1StillColliding;
    }

    public bool GetFurnace2StillColliding()
    {
        return furnace2StillColliding;
    }

    public bool GetAssemblerStillColliding()
    {
        return assemblerStillColliding;
    }
}
