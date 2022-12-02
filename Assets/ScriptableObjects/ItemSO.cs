using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Item")]
public class ItemSO : ScriptableObject 
{
    public string itemName;
    public string type;
    public Sprite itemSprite;
    public float cost;
    public float profit;
    public int hardness;
    public bool isMelted;
    public float quality;
    public float meltingTime;
}