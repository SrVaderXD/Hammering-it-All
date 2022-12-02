using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
   private List<ItemSO> itemList;
   public float shopExpanses {get; private set; }
   [SerializeField] ItemSO bronzeIngot;
   [SerializeField] ItemSO ironIngot;
   [SerializeField] ItemSO goldIngot;
   [SerializeField] ItemSO woodMisc;
   [SerializeField] ItemSO leatherMisc;
   [SerializeField] ItemSO metalMisc;
   [SerializeField] CoinsEarned coinsEarned;
   
   //private ItemAssets itemAssets;
   private void Awake() {
      coinsEarned = FindObjectOfType<CoinsEarned>();
      itemList = new List<ItemSO>();
      
      AddItem(bronzeIngot);
      AddItem(ironIngot);
      AddItem(goldIngot);
      AddItem(woodMisc);
      AddItem(leatherMisc);
      AddItem(metalMisc);
   }
   public void AddItem(ItemSO item){
      itemList.Add(item);
   }

   public List<ItemSO> GetItemList(){
      return itemList;
   }

   public List<ItemSO> GetIngotPileItems()
   {
      List<ItemSO> resultList = new List<ItemSO>();
      foreach (ItemSO aitem in this.itemList){
            if(aitem.type == "Ingot")
            {
               resultList.Add(aitem);
            }
      }
      return resultList;
   }

   public List<ItemSO> GetMiscChestItems()
   {
      List<ItemSO> resultList = new List<ItemSO>();
      foreach (ItemSO aitem in this.itemList){
            if(aitem.type == "Misc")
            {
               resultList.Add(aitem);
            }
      }
      return resultList;
   }

   public void AddExpenses(float cost)
   {
      this.shopExpanses += cost;
      coinsEarned.SetCoinsSpent(cost);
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
