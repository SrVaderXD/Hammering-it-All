using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliverOrder : MonoBehaviour
{
    public void Deliver(PlayerInventory playerInventory)
    {
        if (playerInventory.heldItem == null & playerInventory.heldSword != null)
        {
            //TODO: somar e salvar esse valor em algum lugar
            float moneyGained = playerInventory.heldSword.GetSwordPrice();
            playerInventory.DestroyChildren();
            playerInventory.heldSword = null;
        }

        else 
        {
            Debug.Log("Can't deliver that or i'm empty handed!");
        }
    }
}

//checar hash, se for igual:
//entrega
//apaga na fila