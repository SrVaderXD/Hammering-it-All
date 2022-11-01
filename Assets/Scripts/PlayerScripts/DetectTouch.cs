using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectTouch : MonoBehaviour
{
    PlayerInventory playerInventory;
    IngotProcessor ingotProcessor;
    CollisionHandler collisionHandler;
    void Awake()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        ingotProcessor = FindObjectOfType<IngotProcessor>();
        collisionHandler = FindObjectOfType<CollisionHandler>();
    }
    public Transform DetectTouchedObject(Touch touch)
    {
        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit raycastHit;
        if (Physics.Raycast(ray, out raycastHit))
        {
            if (raycastHit.collider.CompareTag("Furnace1"))
            {
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetStillColliding())
                {
                    playerInventory.PickItemFromFurnace(ingotProcessor);
                    return null;
                }
                return GameObject.FindGameObjectsWithTag("Furnace1")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("Furnace2"))
            {
                if (ingotProcessor.GetItemIsPickable() && collisionHandler.GetStillColliding())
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
                return GameObject.FindGameObjectsWithTag("Assembler")[0].transform.Find("Waypoint");
            }
            else
                return null;
        }
        return null;
    }
}
