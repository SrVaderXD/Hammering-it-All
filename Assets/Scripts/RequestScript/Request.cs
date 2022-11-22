using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Request : MonoBehaviour
{
    private Inventory inventory;
    private List<Item> ingotList;
    private List<Item> miscList;

    public Request()
    {
        inventory = new Inventory();
        ingotList = new List<Item>();
        ingotList.AddRange(inventory.GetIngotPileItems());
        miscList = new List<Item>();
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

    public List<Item> GetIngotList()
    {
        return this.ingotList;
    }

    public List<Item> GetMiscList()
    {
        return this.miscList;
    }
}
