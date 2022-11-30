using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliverOrder : MonoBehaviour
{
    PlayerInventory playerInventory;
    OrderController orderController;

    void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        orderController = FindObjectOfType<OrderController>();
    }

    public void Deliver()
    {
        if (playerInventory.heldItem == null & playerInventory.heldSword != null)
        {
            if (CheckHash())
            {
                //TODO: somar e salvar esse valor em algum lugar
                float moneyGained = playerInventory.heldSword.GetSwordPrice();
                playerInventory.DestroyChildren();
                playerInventory.heldSword = null;
            }

            else
            {
                Debug.Log("Wrong sword");
            }
        }

        else
        {
            Debug.Log("Can't deliver that or i'm empty handed!");
        }
    }

    bool CheckHash()
    {
        for (int i = 0; i < 3; i++)
        {
            if (orderController.orders[i] != null)
            {
                if (playerInventory.heldSword.GetSwordName() == orderController.orders[i].name)
                {
                    orderController.RemoveOrderFromQueue(i);
                    return true;
                }
            }
        }

        return false;
    }

}

//checar hash, se for igual:
//entrega
//apaga na fila