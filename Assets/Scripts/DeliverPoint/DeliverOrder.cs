using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliverOrder : MonoBehaviour
{
    PlayerInventory playerInventory;
    OrderController orderController;
    CoinsEarned coinsEarned;

    void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        orderController = FindObjectOfType<OrderController>();
        coinsEarned = FindObjectOfType<CoinsEarned>();
    }

    public void Deliver()
    {
        if (playerInventory.heldItem == null & playerInventory.heldSword != null)
        {
            if (CheckHash())
            {
                float moneyGained = playerInventory.heldSword.GetSwordPrice();
                coinsEarned.SetCoinsEarned(moneyGained);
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