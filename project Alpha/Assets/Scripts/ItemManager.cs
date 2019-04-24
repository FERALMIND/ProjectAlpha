using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//For inventory management like adding and removing items from the inventory
public class ItemManager : MonoBehaviour
{
    public GameObject itemTemplate;
    //public ItemStats[] items;
    public ItemStats[] playerItems;
    public Dictionary<string, int> PlayerStartItems = new Dictionary<string, int>();
    public DeckManager deck;
    
    public void AddItems()
    {

        PlayerStartItems.Add("ring of water", 2);
        PlayerStartItems.Add("amulet of mischief", 2);

    }

    public void Awake()
    {

        AddItems();
        playerItems = new ItemStats[2];

        /*int count = 0;
        foreach (var n in deck.playerStartPack.Keys)
        {
            for (int i = 0; i < deck.playerStartPack[n]; i++)
            {
                foreach (items.itemstats t in items)
                {
                    if (t.name.Equals(n))
                    {
                        playerItems[count] = t;
                    }
                }
                count++;
            }
        }
    }

    public void RemoveItem(GameObject t)
    {

        if (t.GetComponent<Item>.itemstats.Destroyed)
        {
            Destroy(t);
        }*/

    }

}
