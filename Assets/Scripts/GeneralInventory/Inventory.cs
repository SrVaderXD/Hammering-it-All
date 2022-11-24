using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
   private List<Item> itemList;
   public float shopExpanses {get; private set; }

   [SerializeField] ItemSO bronzeIngot;
   [SerializeField] ItemSO ironIngot;
   [SerializeField] ItemSO goldIngot;
   [SerializeField] ItemSO wood;
   [SerializeField] ItemSO leather;
   [SerializeField] ItemSO metal;
   //private ItemAssets itemAssets;
   public Inventory() 
   {
      
      // itemList = new List<Item>();
      // //itemAssets = new ItemAssets();
      // Item bronzeIngot = new Item();
      // bronzeIngot.SetItemName("Bronze Ingot");
      // bronzeIngot.SetItemType("ingot");
      // //bronzeIngot.SetItemSprite(itemAssets.bronzeIngotSprite);
      // bronzeIngot.SetItemCost(1.0f);
      // bronzeIngot.SetItemProfit(0.0f);
      // bronzeIngot.SetItemHardness(1);
      // bronzeIngot.SetIsMelted(false);
      // bronzeIngot.SetItemQuality(0.0f);

      // Item ironIngot = new Item();
      // ironIngot.SetItemName("Iron Ingot");
      // ironIngot.SetItemType("ingot");
      // // ironIngot.SetItemSprite(itemAssets.ironIngotSprite);
      // ironIngot.SetItemCost(2.0f);
      // ironIngot.SetItemProfit(0.0f);
      // ironIngot.SetItemHardness(2);
      // ironIngot.SetIsMelted(false);
      // ironIngot.SetItemQuality(0.0f);

      // Item goldIngot = new Item();
      // goldIngot.SetItemName("Gold Ingot");
      // goldIngot.SetItemType("ingot");
      // // goldIngot.SetItemSprite(itemAssets.goldIngotSprite);
      // goldIngot.SetItemCost(3.0f);
      // goldIngot.SetItemProfit(0.0f);
      // goldIngot.SetItemHardness(3);
      // goldIngot.SetIsMelted(false);
      // goldIngot.SetItemQuality(0.0f);

      // Item woodMisc = new Item();
      // woodMisc.SetItemName("Wood");
      // woodMisc.SetItemType("misc");
      // // woodMisc.SetItemSprite(itemAssets.woodMiscSprite);
      // woodMisc.SetItemCost(3.0f);
      // woodMisc.SetItemProfit(0.0f);
      // woodMisc.SetItemHardness(3);
      // woodMisc.SetIsMelted(false);
      // woodMisc.SetItemQuality(0.0f);

      // AddItem(bronzeIngot);
      // AddItem(ironIngot);
      // AddItem(goldIngot);
      // AddItem(woodMisc);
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

   public List<Item> GetMiscChestItems()
   {
      List<Item> resultList = new List<Item>();
      foreach (Item aitem in GetItemList()){
            if(aitem.GetItemType() == "misc")
            {
               resultList.Add(aitem);
            }
      }
      return resultList;
   }

   public void AddExpenses(float cost)
   {
      this.shopExpanses += cost;
      Debug.Log("Gastos: " + this.shopExpanses);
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
