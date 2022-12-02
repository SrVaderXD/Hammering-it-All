using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinsEarned : MonoBehaviour
{
    [SerializeField] float coins = 0f;

    [SerializeField] private TMP_Text uicoins;

    private void Awake()
    {
        uicoins.text = coins.ToString();
    }
    //GETTERS
    public float GetCoins()
    {
        return coins;
    }

    //SETTERS
    public void SetCoinsEarned(float swordPrice)
    {
        this.coins += swordPrice;
        uicoins.text = coins.ToString();
    }

    public void SetCoinsSpent(float coinsspent)
    {
        this.coins -= coinsspent;
        uicoins.text = this.coins.ToString();
        Debug.Log(coins);
    }
}
