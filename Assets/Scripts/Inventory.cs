using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory
{
   private List<Item> itemList;
   public float shopExpanses {get; private set; }
   public Inventory() {
      itemList = new List<Item>();
      AddItem(new Item {itemName = Item.ItemName.bronzeIngot, itemType = Item.ItemType.Ingot, cost = 1.0f, profit = 0.0f, hardness = 1, isMelted = false, quality = 0});
      AddItem(new Item {itemName = Item.ItemName.ironIngot, itemType = Item.ItemType.Ingot, cost = 1.0f, profit = 0.0f, hardness = 1, isMelted = false, quality = 0});
      AddItem(new Item {itemName = Item.ItemName.goldIngot, itemType = Item.ItemType.Ingot, cost = 1.0f, profit = 0.0f, hardness = 1, isMelted = false, quality = 0});
      AddItem(new Item {itemName = Item.ItemName.woodMisc, itemType = Item.ItemType.Misc, cost = 1.0f, profit = 0.0f, hardness = 1, isMelted = false, quality = 0});
      

   //    public string name;
   //  public string type;
   //  public Sprite itemSprite;
   //  public float cost;
   //  public float profit;
   //  public int hardness;
   //  public bool isMelted;
   //  public float quality;
      Debug.Log(itemList.Count);
   }

   public void AddItem(Item item){
      itemList.Add(item);
   }

   public List<Item> GetItemList(){
      return itemList;
   }

   public void addExpenses(Item item)
   {
      this.shopExpanses += item.cost;
   }

   public void removeExpenses(Item item)
   {
      this.shopExpanses -= item.cost;
   }

   public void resetExpenses(Item item)
   {
      this.shopExpanses = 0.0f;
   }
}
