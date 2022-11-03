using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldHandler : MonoBehaviour
{
    private float balance;

    void Awake()
    {
        this.balance = 0.0f;
    }

    public float GetBalance()
    {
        return this.balance;
    }

    public void SetBalance(float balance)
    {
        this.balance = balance;
    }
}