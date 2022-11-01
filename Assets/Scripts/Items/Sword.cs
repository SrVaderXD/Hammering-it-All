using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] string swordName;
    [SerializeField] float swordPrice;
    [SerializeField] Sprite[] swordSprites;

    //GETTERS
    public string GetSwordName()
    {
        return swordName;
    }

    public float GetSwordPrice()
    {
        return swordPrice;
    }

    //SETTERS
    public void SetSwordName(string swordName)
    {
        this.swordName = swordName;
    }

    public void SetSwordPrice(float swordPrice)
    {
        this.swordPrice = swordPrice;
    }

    public void SetSprites(Sprite hilt, Sprite blade)
    {
        this.swordSprites[0] = hilt;
        this.swordSprites[1] = blade;
    }

    public void ChangeSprites()
    {
        if (swordSprites[0] == null || swordSprites[1] == null)
        {
            return;
        }

        SpriteRenderer hiltSpriteRenderer;
        SpriteRenderer bladeSpriteRenderer;
        hiltSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        bladeSpriteRenderer = transform.GetChild(1).GetComponent<SpriteRenderer>();
        hiltSpriteRenderer.sprite = swordSprites[0];
        bladeSpriteRenderer.sprite = swordSprites[1];
    }
}
