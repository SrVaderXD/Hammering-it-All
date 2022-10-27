using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Inventory : MonoBehaviour
{
    private Inventory inventory;
    private Transform itemUIBackground;
    private Transform itemUIBackgroundImage;
    private Transform itemSlotContainer;
    private Transform itemSlotTemplate;
    private Item.ItemType itemType;
    private bool showInventory;

    private void Awake() 
    {
        itemUIBackground = transform.Find("itemUIBackground");
        itemUIBackgroundImage = itemUIBackground.Find("itemUIBackgroundImage");
        itemSlotContainer = transform.Find("itemSlotContainer");
        itemSlotTemplate = itemSlotContainer.Find("itemSlotTemplate");
    }
    public void SetInventory(Inventory inventory, Item.ItemType itemType, bool showInventory)
    {
        this.inventory = inventory;
        this.itemType = itemType;
        this.showInventory = showInventory;
        RefreshInventoryItems(showInventory);
    }

    private void RefreshInventoryItems(bool showInventory) {
            RectTransform itemBackgoundRectTransform = Instantiate(itemUIBackground, itemUIBackgroundImage).GetComponent<RectTransform>();
            itemBackgoundRectTransform.gameObject.SetActive(true);
            itemBackgoundRectTransform.anchoredPosition = new Vector2(-22, 26);

            int x = 0;
            int y = 0;
            float itemSlotCellSize = 100f;
            foreach (Item aitem in inventory.GetItemList()){
                if(aitem.itemType == this.itemType)
                {
                RectTransform itemSlotRectTransform = Instantiate(itemSlotTemplate, itemSlotContainer).GetComponent<RectTransform>();
                itemSlotRectTransform.tag = aitem.itemType.ToString();
                itemSlotRectTransform.name = aitem.itemName.ToString();
                itemSlotRectTransform.gameObject.SetActive(showInventory);
                itemSlotRectTransform.anchoredPosition = new Vector2(x * itemSlotCellSize, y * itemSlotCellSize);
                Image image = itemSlotRectTransform.Find("Image").GetComponent<Image>();
                image.sprite = aitem.GetSprite();
                x++; 
                }
            if (x >= 2) {
                x = 0;
                y--;
            }
        }
    }

    public void CloseInventory()
    {
        if(this.showInventory == true){
            RefreshInventoryItems(false);
            this.showInventory = false;
        }
    }
}