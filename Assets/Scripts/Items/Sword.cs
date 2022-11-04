using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] string swordName;
    [SerializeField] float swordPrice;
    [SerializeField] Sprite hiltSprite;
    [SerializeField] Sprite bladeSprite;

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
        this.hiltSprite = hilt;
        this.bladeSprite = blade;
    }

    public void ChangeSprites()
    {
        if (hiltSprite == null || bladeSprite == null)
        {
            return;
        }

        SpriteRenderer hiltSpriteRenderer;
        SpriteRenderer bladeSpriteRenderer;
        hiltSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        bladeSpriteRenderer = transform.GetChild(1).GetComponent<SpriteRenderer>();
        hiltSpriteRenderer.sprite = hiltSprite;
        bladeSpriteRenderer.sprite = bladeSprite;
    }
}
