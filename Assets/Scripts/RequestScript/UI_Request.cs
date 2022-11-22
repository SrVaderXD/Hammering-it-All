using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Request : MonoBehaviour
{
    private Transform requestUIBackground;
    private Transform requestUIBackgroundImage;
    private Transform requestSlotContainer;
    private Transform requestSlotTemplate;
    private Transform hiltSlot;
    private Transform bladeSlot;
    private Request request;
    private bool showRequest;
    private string blade;
    private Item hiltMaterial;
    private Item bladeMaterial;
    private int index;
    private Inventory inventory;
    private int x = 1207;
    private int y = 0;
    ItemsData itemsData;

    void Awake()
    {
        request = new Request();
        inventory = new Inventory();
        requestUIBackground = transform.Find("requestUIBackground");
        requestUIBackgroundImage = requestUIBackground.Find("requestUIBackgroundImage");
        requestSlotContainer = transform.Find("requestSlotContainer");
        requestSlotTemplate = requestSlotContainer.Find("requestSlotTemplate");
        itemsData = FindObjectOfType<ItemsData>();
        createRequest(true, 3);
    }

    private void createRequest(bool showRequest, int numberOfRequests)
    {
        while (numberOfRequests > 0)
        {
            index = Random.Range(0, request.GetIngotList().Count);
            this.bladeMaterial = request.GetIngotList()[index];
            index = Random.Range(0, request.GetMiscList().Count);
            this.hiltMaterial = request.GetMiscList()[0];

            RectTransform itemBackgoundRectTransform = Instantiate(requestUIBackground, requestUIBackgroundImage).GetComponent<RectTransform>();
            itemBackgoundRectTransform.gameObject.SetActive(true);
            itemBackgoundRectTransform.anchoredPosition = new Vector2(x, y);

            RectTransform requestSlotRectTransform = Instantiate(requestSlotTemplate, requestSlotContainer).GetComponent<RectTransform>();
            requestSlotRectTransform.name = requestName(hiltMaterial, bladeMaterial);
            requestSlotRectTransform.gameObject.SetActive(showRequest);
            requestSlotRectTransform.anchoredPosition = new Vector2(30, y);
            
            Image bladeMaterialImage = requestSlotRectTransform.Find("bladeMaterialSlot").GetComponent<Image>();
            Image hiltMaterialImage = requestSlotRectTransform.Find("hiltMaterialSlot").GetComponent<Image>();
            Image hiltSlotImage = requestSlotRectTransform.Find("hiltSlot").GetComponent<Image>();
            Image bladeSlotImage = requestSlotRectTransform.Find("bladeSlot").GetComponent<Image>();

            bladeMaterialImage.sprite = itemsData.GetIngotSprite(bladeMaterial.GetItemName());
            hiltMaterialImage.sprite = itemsData.GetMiscSprite(hiltMaterial.GetItemName());
            hiltSlotImage.sprite = itemsData.GetHiltSprite(hiltMaterial.GetItemName());
            bladeSlotImage.sprite = itemsData.GetBladeSprite(bladeMaterial.GetItemName());

            numberOfRequests -= 1;
            y = y - 300;
            Debug.Log("Request x = " + x);
        }
    }

    public string requestName(Item held, Item blade)
    {
        string requestName = this.bladeMaterial.GetItemName() + this.hiltMaterial.GetItemName();
        this.bladeMaterial.GetItemName();
        return requestName;
    }
}
