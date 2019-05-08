using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//For inventory management like adding and removing items from the inventory
public class ItemManager : MonoBehaviour
{

    public ItemStats[] items;
    public Item[] playeritems;
    public int slots = 6;

    public void GetCard(GameObject obj)
    {

        Card c = obj.GetComponent<Card>();
        int index = FindFreeSlot();

        foreach (ItemStats it in items)
            if (it.name == c.cardStat.name)
            {
                playeritems[index].itemStat = it;
                playeritems[index].ControlButton.SetActive(true);
            }


    }

    public int FindFreeSlot()
    {

        for (int i = 0; i < 6; i++)
            if (playeritems[i] == null)
                return i;

        return -1;
    }


}
