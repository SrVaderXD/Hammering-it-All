using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BladeData : MonoBehaviour
{
    [SerializeField] Sprite[] blades;
    public Sprite GetSprite(string itemName)
    {
        switch(itemName)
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

    public string GetBladeName(string itemName)
    {
        switch(itemName)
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
}
