using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashScript : MonoBehaviour
{
    PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
    }

    public void DestroyEverything()
    {
        if (playerInventory.heldItem != null || playerInventory.heldSword != null)
            playerInventory.DestroyChildren();
    }
}
