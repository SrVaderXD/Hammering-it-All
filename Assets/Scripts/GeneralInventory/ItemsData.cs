using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsData : MonoBehaviour
{
    [SerializeField] Sprite[] ingots;
    [SerializeField] Sprite[] miscs;
    [SerializeField] Sprite[] blades;
    [SerializeField] Sprite[] hilts;

    //Sprite Getters
    public Sprite GetIngotSprite(string itemName)
    {
        switch (itemName)
        {
            case "Bronze Ingot":
                return ingots[0];

            case "Iron Ingot":
                return ingots[1];

            case "Gold Ingot":
                return ingots[2];

            default:
                return null;
        }
    }

    public Sprite GetBladeSprite(string itemName)
    {
        switch (itemName)
        {
            case "Bronze Ingot":
                return blades[0];

            case "Iron Ingot":
                return blades[1];

            case "Gold Ingot":
                return blades[2];

            default:
                return null;
        }
    }

    public Sprite GetMiscSprite(string itemName)
    {
        switch (itemName)
        {
            case "Wood":
                return miscs[0];
            case "Leather":
                return miscs[1];
            case "Metal":
                return miscs[2];

            default:
                return null;
        }
    }

    public Sprite GetHiltSprite(string itemName)
    {
        switch (itemName)
        {
            case "Wood":
                return hilts[0];
            case "Leather":
                return hilts[1];
            case "Metal":
                return hilts[2];

            default:
                return null;
        }
    }


    //Name Setters 
    public string SetBladeName(string itemName)
    {
        switch (itemName)
        {
            case "Bronze Ingot":
                return "Bronze Blade";

            case "Iron Ingot":
                return "Iron Blade";

            case "Gold Ingot":
                return "Gold Blade";

            default:
                return "";
        }
    }

    public string SetHiltName(string itemName)
    {
        switch (itemName)
        {
            case "Wood":
                return "Wood Hilt";
            case "Leather":
                return "Leather Hilt";
            case "Metal":
                return "Metal Hilt";
            default:
                return "";
        }
    }
}