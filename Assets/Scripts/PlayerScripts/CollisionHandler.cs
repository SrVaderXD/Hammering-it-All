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
    Assembler assembler;
    DeliverOrder deliverOrder;
    TrashScript trashScript;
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

        else if (col.gameObject.CompareTag("BronzePile"))
        {
            Debug.Log("Get item from BronzePile");
            playerInventory.PickItemFromStorage(ingotPileInventory.ingots, 0);
        }

        else if (col.gameObject.CompareTag("IronPile"))
        {
            Debug.Log("Get item from IronPile");
            playerInventory.PickItemFromStorage(ingotPileInventory.ingots, 1);
        }

        else if (col.gameObject.CompareTag("GoldPile"))
        {
            Debug.Log("Get item from GoldPile");
            playerInventory.PickItemFromStorage(ingotPileInventory.ingots, 2);
        }

        else if (col.gameObject.CompareTag("WoodChest"))
        {
            Debug.Log("Get item from WoodChest");
            playerInventory.PickItemFromStorage(miscChestMockedInventory.miscMaterials, 0);
        }

        else if (col.gameObject.CompareTag("LeatherChest"))
        {
            Debug.Log("Get item from LeatherChest");
            playerInventory.PickItemFromStorage(miscChestMockedInventory.miscMaterials, 1);
        }

        else if (col.gameObject.CompareTag("MetalChest"))
        {
            Debug.Log("Get item from MetalChest");
            playerInventory.PickItemFromStorage(miscChestMockedInventory.miscMaterials, 2);
        }

        else if (col.gameObject.CompareTag("Assembler"))
        {
            Debug.Log("Open Assembler Menu");
            assembler = col.gameObject.transform.parent.GetComponent<Assembler>();
            assembler.ValidateHeldItem();
        }

        else if (col.gameObject.CompareTag("DeliverPoint"))
        {
            deliverOrder = col.gameObject.transform.parent.GetComponent<DeliverOrder>();
            deliverOrder.Deliver();
        }

        else if (col.gameObject.CompareTag("Trash"))
        {
            trashScript = col.gameObject.transform.parent.GetComponent<TrashScript>();
            trashScript.DestroyEverything();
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
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Furnace1"))
            furnace1StillColliding = false;

        else if (col.gameObject.CompareTag("Furnace2"))
            furnace2StillColliding = false;

        else if (col.gameObject.CompareTag("Assembler"))
            assemblerStillColliding = false;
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
