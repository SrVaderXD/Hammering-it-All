using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinsEarned : MonoBehaviour
{
    [SerializeField] float coins = 0f;

    //GETTERS
    public float GetCoins()
    {
        return coins;
    }

    //SETTERS
    public void SetCoinsEarned(float swordPrice)
    {
        this.coins += swordPrice;
    }
}
