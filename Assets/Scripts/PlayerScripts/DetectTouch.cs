using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectTouch : MonoBehaviour
{
    PlayerInventory playerInventory;
    IngotProcessor ingotProcessor;
    Assembler assembler;
    CollisionHandler collisionHandler;
    PowerBarMiniGame powerBarMiniGame;

    void Awake()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        assembler = FindObjectOfType<Assembler>();
        collisionHandler = FindObjectOfType<CollisionHandler>();
        powerBarMiniGame = FindObjectOfType<PowerBarMiniGame>();
    }

    public Transform DetectTouchedObject(Touch touch)
    {
        if (powerBarMiniGame.GetInMiniGame())
            return null;

        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit raycastHit;

        if (Physics.Raycast(ray, out raycastHit))
        {
            if (raycastHit.collider.CompareTag("Furnace1"))
            {
                ingotProcessor = GameObject.Find("Furnace1").GetComponent<IngotProcessor>();
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetFurnace1StillColliding())
                {
                    playerInventory.PickItemFromFurnace(ingotProcessor);
                    return null;
                }
                return GameObject.Find("Furnace1").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Furnace2"))
            {
                ingotProcessor = GameObject.Find("Furnace2").GetComponent<IngotProcessor>();
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetFurnace2StillColliding())
                {
                    playerInventory.PickItemFromFurnace(ingotProcessor);
                    return null;
                }
                return GameObject.Find("Furnace2").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Anvil"))
            {
                return GameObject.Find("Anvil").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("MiscChest"))
            {
                return GameObject.Find("MiscChest").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("IngotPile"))
            {
                return GameObject.Find("IngotPile").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("SmithingTable"))
            {
                return GameObject.Find("SmithingTable").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Assembler"))
            {
                if (assembler.CheckIfTableIsFull() && collisionHandler.GetAssemblerStillColliding())
                {
                    assembler.StartHammering();
                    return null;
                }
                return GameObject.Find("Assembler").transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("DeliverPoint"))
            {
                return GameObject.Find("DeliverPoint").transform.Find("Waypoint");
            }

            else
                return null;
        }
        return null;
    }
}
