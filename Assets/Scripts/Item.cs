using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item
{
    private string name {get; set;}
    private string type {get; set;}
    private double cost {get; set;}
    private double profit {get; set;}
    //private Sprite icon{get; set;}

    public Item(string name, string type, double cost, double profit) 
    {
        this.name = name;
        this.type = type;
        this.cost = cost;
        this.profit = profit;
    }
}