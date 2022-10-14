using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IngotInventoryReference : MonoBehaviour
{
    public Image Icon;
    public Text CountText;
    public Item _Item {get; private set;}

    public void SetValues(Item item)
    {
        _Item = item;
        Icon.sprite = item.itemSprite;
        UpdateCount();
    }

    private void UpdateCount()
    {
        CountText.text = "x" + _Item.Count.ToString();
    }
}
