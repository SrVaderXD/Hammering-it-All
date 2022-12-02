using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderController : MonoBehaviour
{
    public RectTransform[] orders;
    CreateOrder createOrder;
    bool startChecking = false;

    void Start()
    {
        createOrder = FindObjectOfType<CreateOrder>();
        StartCoroutine(AddOrderToQueue());
    }

    void Update()
    {
        ManageQueue();
    }

    bool CheckEmptyQueue()
    {
        int count = 0;
        for (int i = 0; i < 3; i++)
        {
            if (orders[i] == null)
                count++;
        }

        if (count == 3)
            return true;

        return false;
    }

    IEnumerator AddOrderToQueue()
    {
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(6);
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
                    startChecking = true;
                }

                Transform child = orders[i].transform;
                child.SetParent(this.transform);
            }
        }
    }
    public void RemoveOrderFromQueue(int index)
    {
        orders[index] = null;
        Destroy(transform.GetChild(index).gameObject);
    }

    void ManageQueue()
    {
        if (startChecking)
        {
            if (orders[0] == null)
            {
                startChecking = false;
                StartCoroutine(MoveToFirstOrder());
                StartCoroutine(FillOrder());
            }

            if (orders[1] == null)
            {
                startChecking = false;
                StartCoroutine(MoveToSecondOrder());
                StartCoroutine(FillOrder());
            }

            if (orders[2] == null)
            {
                startChecking = false;
                StartCoroutine(FillOrder());
            }
        }
    }

    IEnumerator MoveToFirstOrder()
    {
        yield return new WaitForSeconds(0.8f);
        orders[1].anchoredPosition = new Vector2(2381, 1090);
        orders[2].anchoredPosition = new Vector2(2381, 690);
        orders[0] = orders[1];
        orders[1] = orders[2];
    }

    IEnumerator MoveToSecondOrder()
    {
        yield return new WaitForSeconds(0.8f);
        orders[2].anchoredPosition = new Vector2(2381, 690);
        orders[1] = orders[2];
    }

    IEnumerator FillOrder()
    {
        yield return new WaitForSeconds(3.8f);
        orders[2] = createOrder.CreateOrders(-800);
        startChecking = true;
        Transform child = orders[2].transform;
        child.SetParent(this.transform);
    }
}