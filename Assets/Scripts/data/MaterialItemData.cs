using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/MaterialItem")]
public class MaterialItemData : ScriptableObject 
{
    public string name;
    public string type;
    public Sprite itemSprite;
    public float cost;
    public float harndness;
    public bool isMelted;  
}