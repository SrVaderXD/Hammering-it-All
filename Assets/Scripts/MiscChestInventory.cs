using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiscChestInventory : MonoBehaviour 
{
    private Miscitems[] inventory;
    // Start is called before the first frame update
    void Awake()
    {
        fillInventory();

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void fillInventory () {
        //inventory = new Miscitems[] {Name = "wood", Type = "mis", Cost = 1.0, Profit = 1.5};
        foreach (var teste in inventory) {
            Debug.Log(inventory);
        }
    }
}



public class Miscitems : Item
{
    public Miscitems(string material) : base("","", 0.0, 0.0){
        
    }
}