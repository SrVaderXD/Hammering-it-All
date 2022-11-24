using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneralInventory : MonoBehaviour
{
    private Inventory inventory;
    [SerializeField] private UI_Inventory uiInventory;

    private void Awake(){
        // inventory = FindObjectOfType<Inventory>();
        // uiInventory.SetInventory(inventory, "ingot", true);
    }
}
