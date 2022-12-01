using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderController : MonoBehaviour
{
    [SerializeField] RectTransform[] orders;
    CreateOrder createOrder;

    void Start()
    {
        createOrder = FindObjectOfType<CreateOrder>();
        StartCoroutine(AddOrderToQueue());
    }

    // bool CheckEmptyQueue()
    // {
    //     int count = 0;
    //     for (int i = 0; i < 3; i++)
    //     {
    //         if (orders[i] == null)
    //             count++;
    //     }

    //     if (count == 3)
    //         return true;
            
    //     return false;
    // }

    IEnumerator AddOrderToQueue()
    {
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1);
            if (orders[i] == null)
            {
                if (i == 0)
                {
                    orders[i] = createOrder.CreateOrders(0);
                }

                if (i == 1)
                {
                    orders[i] = createOrder.CreateOrders(-400);
                }

                if (i == 2)
                {
                    orders[i] = createOrder.CreateOrders(-800);
                }

                Transform child = orders[i].transform;
                child.SetParent(this.transform);
            }
        }
    }
}

//primeiro verificar se a fila ta vazia
//se tiver, adicionar no 0, 1 e 2 respectivamente (com delay)
//senão:
//  caso1: i0 vazio e o resto cheio -> i1 sobe para i0, i2 para i1 e adiciona um novo no i2(com delay)
//  caso2: i1 vazio e o resto cheio -> i0 mantem, i2 sobe para i1 e adiciona um novo no i2(com delay)
//  caso3: i2 vazio e o resto cheio -> mantem todos e adiciona novo no i2
