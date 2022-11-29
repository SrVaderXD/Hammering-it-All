using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderLists : MonoBehaviour
{
    private Inventory inventory;
    private List<ItemSO> ingotList;
    private List<ItemSO> miscList;

    public OrderLists()
    {
        inventory = FindObjectOfType<Inventory>();
        ingotList = new List<ItemSO>();
        ingotList.AddRange(inventory.GetIngotPileItems());
        miscList = new List<ItemSO>();
        miscList.AddRange(inventory.GetMiscChestItems());
    }

    public void SetMiscList()
    {
        this.miscList = inventory.GetMiscChestItems();
    }

    public void SetIngotList()
    {
        ingotList = inventory.GetIngotPileItems();
    }

    public List<ItemSO> GetIngotList()
    {
        return this.ingotList;
    }

    public List<ItemSO> GetMiscList()
    {
        return this.miscList;
    }
}