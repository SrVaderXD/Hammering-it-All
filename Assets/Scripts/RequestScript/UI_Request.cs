using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Request : MonoBehaviour
{
    private Transform requestUIBackground;
    private Transform requestSlotContainer;
    private Transform requestSlotTemplate;
    private Request request;
    private ItemSO hiltMaterial;
    private ItemSO bladeMaterial;
    private int index;
    private Inventory inventory;
    private int x = 1207;
    private int y = 0;
    ItemsData itemsData;

    //STRINGS PARA OS NOMES
    //TIMER
    //ADICIONA COMO FILHO NUM OBJETO VAZIO E DEPOIS NUM ARRAY
    //VALIDA STRING DO NOME
    //DELETA
    //OBJETO VAZIO VAI COORDENAR TUDO
    void Awake()
    {
        request = new Request();
        inventory = FindObjectOfType<Inventory>();
        requestUIBackground = transform.Find("requestUIBackground");
        requestSlotContainer = transform.Find("requestSlotContainer");
        requestSlotTemplate = requestSlotContainer.Find("requestSlotTemplate");
        itemsData = FindObjectOfType<ItemsData>();
        createRequest();
    }

    public void createRequest()
    {
        index = Random.Range(0, request.GetIngotList().Count);
        this.bladeMaterial = request.GetIngotList()[index];
        index = Random.Range(0, request.GetMiscList().Count);
        this.hiltMaterial = request.GetMiscList()[index];

        RectTransform requestSlotRectTransform = Instantiate(requestSlotTemplate, requestSlotContainer).GetComponent<RectTransform>();
        requestSlotRectTransform.name = this.MaterialIngotToHash(bladeMaterial.itemName) + this.MaterialMiscToHash(hiltMaterial.itemName);
        requestSlotRectTransform.gameObject.SetActive(true);
        requestSlotRectTransform.anchoredPosition = new Vector2(30, y);

        Image bladeMaterialImage = requestSlotRectTransform.Find("bladeMaterialSlot").GetComponent<Image>();
        Image hiltMaterialImage = requestSlotRectTransform.Find("hiltMaterialSlot").GetComponent<Image>();
        Image hiltSlotImage = requestSlotRectTransform.Find("hiltSlot").GetComponent<Image>();
        Image bladeSlotImage = requestSlotRectTransform.Find("bladeSlot").GetComponent<Image>();

        bladeMaterialImage.sprite = itemsData.GetIngotSprite(bladeMaterial.itemName);
        hiltMaterialImage.sprite = itemsData.GetMiscSprite(hiltMaterial.itemName);

        bladeSlotImage.sprite = itemsData.GetBladeSprite(bladeMaterial.itemName);
        hiltSlotImage.sprite = itemsData.GetHiltSprite(hiltMaterial.itemName);

        requestSlotRectTransform.gameObject.AddComponent<RequestTimer>();
    }

    string MaterialIngotToHash(string ingotName)
    {
        switch (ingotName)
        {
            case "Bronze Ingot":
                return "1";

            case "Iron Ingot":
                return "9";

            case "Gold Ingot":
                return "5";

            default:
                return "";
        }
    }

    string MaterialMiscToHash(string miscName)
    {
        switch (miscName)
        {
            case "Wood":
                return "8";

            case "Leather":
                return "10";

            case "Metal":
                return "26";

            default:
                return "";
        }
    }
}