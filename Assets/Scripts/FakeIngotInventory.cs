using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FakeIngotInventory : MonoBehaviour
{
    [SerializeField]
    ItemSO[] arrayInventory;

    public List<ItemSO> _Inventory {get; private set;}
    private void Awake() 
    {
        _Inventory = new List<ItemSO>();
        _Inventory = arrayInventory.OrderBy( i => i.name).ToList(); 
    }

    public void AddIngotItem(ItemSO item)
    {
        if(item != null)
            _Inventory.Add(item);
    }

    public void RemoveIngotItem(ItemSO item)
    {
        if (item != null)
            _Inventory.Remove(item);
    }
}
