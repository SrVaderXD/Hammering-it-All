using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FakeIngotInventory : MonoBehaviour
{
    [SerializeField]
    Item[] arrayInventory;

    public List<Item> _Inventory {get; private set;}
    private void Awake() 
    {
        _Inventory = new List<Item>();
        _Inventory = arrayInventory.OrderBy( i => i.name).ToList(); 
    }

    public void AddIngotItem(Item item)
    {
        if(item != null)
            _Inventory.Add(item);
    }

    public void RemoveIngotItem(Item item)
    {
        if (item != null)
            _Inventory.Remove(item);
    }
}
