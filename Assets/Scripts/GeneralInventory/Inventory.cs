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
      Item bronzeIngot = new Item();
      bronzeIngot.SetItemName("bronzeIngot");
      bronzeIngot.SetItemType("ingot");
      // bronzeIngot.SetItemSprite();
      bronzeIngot.SetItemCost(1.0f);
      bronzeIngot.SetItemProfit(0.0f);
      bronzeIngot.SetItemHardness(1);
      bronzeIngot.SetIsMelted(false);
      bronzeIngot.SetItemQuality(0.0f);

      Item ironIngot = new Item();
      ironIngot.SetItemName("ironIngot");
      ironIngot.SetItemType("ingot");
      // ironIngot.SetItemSprite();
      ironIngot.SetItemCost(2.0f);
      ironIngot.SetItemProfit(0.0f);
      ironIngot.SetItemHardness(2);
      ironIngot.SetIsMelted(false);
      ironIngot.SetItemQuality(0.0f);

      Item goldIngot = new Item();
      goldIngot.SetItemName("goldIngot");
      goldIngot.SetItemType("ingot");
      // goldIngot.SetItemSprite();
      goldIngot.SetItemCost(3.0f);
      goldIngot.SetItemProfit(0.0f);
      goldIngot.SetItemHardness(3);
      goldIngot.SetIsMelted(false);
      goldIngot.SetItemQuality(0.0f);

      AddItem(bronzeIngot);
      AddItem(ironIngot);
      AddItem(goldIngot);
      Debug.Log("Itens no inventario: " + itemList.Count);
   }

   public void AddItem(Item item){
      itemList.Add(item);
   }

   public List<Item> GetItemList(){
      return itemList;
   }

   public List<Item> GetIngotPileItems()
   {
      List<Item> resultList = new List<Item>();
      foreach (Item aitem in GetItemList()){
            if(aitem.GetItemType() == "ingot")
            {
               resultList.Add(aitem);
            }
      }
      return resultList;
   }

   public float GetExpenses(){
      return this.shopExpanses;
   }
   public void AddExpenses(float cost)
   {
      this.shopExpanses += cost;
      Debug.Log("Gastos: " + GetExpenses());
   }

   public void RemoveExpenses(float cost)
   {
      this.shopExpanses -= cost;
      Debug.Log("Gastos: " + this.shopExpanses);
   }

   public void ResetExpenses()
   {
      this.shopExpanses = 0.0f;
   }
}
