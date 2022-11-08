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
    private Transform swordSlot;
    private Request request;
    private bool showRequest;
    private string blade;
    private Item hiltMaterial;
    private Item bladeMaterial;
    private int index;
    private Inventory inventory;

    void Awake() 
    {
        request = new Request();
        inventory = new Inventory();
        requestUIBackground = transform.Find("requestUIBackground");
        requestUIBackgroundImage = requestUIBackground.Find("requestUIBackgroundImage");
        requestSlotContainer = transform.Find("requestSlotContainer");
        requestSlotTemplate = requestSlotContainer.Find("requestSlotTemplate");

        createRequest(true);
        createRequest(true);
        createRequest(true);
    } 

    private void createRequest(bool showRequest)
    {   
        index = Random.Range(0,request.GetIngotList().Count);
        this.bladeMaterial = request.GetIngotList()[index];
        index = Random.Range(0,request.GetMiscList().Count);
        this.hiltMaterial = request.GetMiscList()[0];

        Debug.Log("UI_Request.createRequest + heldMaterial " + hiltMaterial.GetItemName());
        Debug.Log("UI_Request.createRequest + bladeMaterial " + bladeMaterial.GetItemName());

        RectTransform itemBackgoundRectTransform = Instantiate(requestUIBackground, requestUIBackgroundImage).GetComponent<RectTransform>();
        itemBackgoundRectTransform.gameObject.SetActive(true);
        itemBackgoundRectTransform.anchoredPosition = new Vector2(1207, 602);

        RectTransform requestSlotRectTransform = Instantiate(requestSlotTemplate, requestSlotContainer).GetComponent<RectTransform>();
        // itemSlotRectTransform.tag = aitem.GetItemType();
        requestSlotRectTransform.name = this.bladeMaterial.GetItemName();
        requestSlotRectTransform.gameObject.SetActive(showRequest);
        requestSlotRectTransform.anchoredPosition = new Vector2(0, 0);
        Image bladeMaterialImage = requestSlotRectTransform.Find("bladeMaterialSlot").GetComponent<Image>();
        Image hiltMaterialImage = requestSlotRectTransform.Find("hiltMaterialSlot").GetComponent<Image>();

        bladeMaterialImage.sprite = bladeMaterial.GetSprite();
        hiltMaterialImage.sprite = hiltMaterial.GetSprite();
    }
}
