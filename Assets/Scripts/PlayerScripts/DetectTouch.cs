using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectTouch : MonoBehaviour
{
    PlayerInventory playerInventory;
    IngotProcessor ingotProcessor;
    AssemblerMocked assemblerMocked;
    CollisionHandler collisionHandler;
    PowerBarMiniGame powerBarMiniGame;

    void Awake()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        ingotProcessor = FindObjectOfType<IngotProcessor>();
        assemblerMocked = FindObjectOfType<AssemblerMocked>();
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
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetFurnace1StillColliding())
                {
                    playerInventory.PickItemFromFurnace(ingotProcessor);
                    return null;
                }
                return GameObject.FindGameObjectsWithTag("Furnace1")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Furnace2"))
            {
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetFurnace2StillColliding())
                {
                    playerInventory.PickItemFromFurnace(ingotProcessor);
                    return null;
                }
                return GameObject.FindGameObjectsWithTag("Furnace2")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Anvil"))
            {
                return GameObject.FindGameObjectsWithTag("Anvil")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("MiscChest"))
            {
                return GameObject.FindGameObjectsWithTag("MiscChest")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("IngotPile"))
            {
                return GameObject.FindGameObjectsWithTag("IngotPile")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("SmithingTable"))
            {
                return GameObject.FindGameObjectsWithTag("SmithingTable")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("Assembler"))
            {
                if (assemblerMocked.CheckIfTableIsFull() && collisionHandler.GetAssemblerStillColliding())
                {
                    assemblerMocked.AssembleItems(playerInventory);
                    return null;
                }
                return GameObject.FindGameObjectsWithTag("Assembler")[0].transform.Find("Waypoint");
            }

            else if (raycastHit.collider.CompareTag("DeliverPoint"))
            {
                return GameObject.FindGameObjectsWithTag("DeliverPoint")[0].transform.Find("Waypoint");
            }

            else
                return null;
        }
        return null;
    }
}
