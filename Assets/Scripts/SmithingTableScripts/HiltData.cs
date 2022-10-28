using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiltData : MonoBehaviour
{
    [SerializeField] Sprite[] hilts;

    public Sprite GetSprite(string itemName)
    {
        switch (itemName)
        {
            case "Wood":
                return hilts[0];

            default:
                return null;
        }
    }

    public string GetHiltName(string itemName)
    {
        switch (itemName)
        {
            case "Wood":
                return "Wood Hilt";

            default:
                return "";
        }
    }
}
