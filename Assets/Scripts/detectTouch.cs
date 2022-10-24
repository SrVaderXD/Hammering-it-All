using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class detectTouch : MonoBehaviour
{
    public Transform DetectTouchedObject(Touch touch)
    {
        Ray ray = Camera.main.ScreenPointToRay(touch.position);
        RaycastHit raycastHit;
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.yellow, 0.2f);
        if (Physics.Raycast(ray, out raycastHit))
        {
            if (raycastHit.collider.CompareTag("Furnace1"))
            {
                Debug.Log("Destination Furnace1");
                return GameObject.FindGameObjectsWithTag("Furnace1")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("Furnace2"))
            {
                Debug.Log("Destination Furnace2");
                return GameObject.FindGameObjectsWithTag("Furnace2")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("Anvil"))
            {
                Debug.Log("Destination Anvil");
                return GameObject.FindGameObjectsWithTag("Anvil")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("MiscChest"))
            {
                Debug.Log("Destination MiscChest");
                return GameObject.FindGameObjectsWithTag("MiscChest")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("IngotPile"))
            {
                Debug.Log("Destination IngotPile");
                return GameObject.FindGameObjectsWithTag("IngotPile")[0].transform.Find("Waypoint");
            }
            else if (raycastHit.collider.CompareTag("SmithingTable"))
            {
                Debug.Log("Destination SmithingTable");
                return GameObject.FindGameObjectsWithTag("SmithingTable")[0].transform.Find("Waypoint");
            }
            else
                return null;
        }
        return null;
    }
}
