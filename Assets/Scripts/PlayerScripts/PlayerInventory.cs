using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public Item inventory;

    void Update()
    {
        if (inventory != null)
        {
            Debug.Log(inventory.name);
        }
    }

    public void PickItem()
    {
        if (inventory == null)
        {
            
        }
    }
}
