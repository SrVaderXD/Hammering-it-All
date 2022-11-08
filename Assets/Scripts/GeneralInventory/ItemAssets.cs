using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemAssets : MonoBehaviour
{
    public static ItemAssets Instance { get; private set;}

    private void Awake() {
        Instance = this;
    }

    public Sprite bronzeIngotSprite; 
    public Sprite ironIngotSprite;
    public Sprite goldIngotSprite;
    public Sprite woodMiscSprite;
}
