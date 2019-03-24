//Script about decks

using System.Collections.Generic;
using UnityEngine;

public struct CooldownCard //card and сooldown points
{
    public int coolpoint;
    public GameObject coolcard;
    public CooldownCard(int c1, GameObject c2)
    {
        coolpoint = c1;
        coolcard = c2;
    }
    public void coolminus()
    {
        coolpoint--;
    }

}
public class DeckManager : MonoBehaviour
{
     
    public GameObject[] cards; //Array of all cards
    public GameObject[] deckCards; //Deck of standart cards 
    public Dictionary<int, int> playerStartPack = new Dictionary<int, int>();// number of cards and name card
    public List<CooldownCard> cooldCards = new List<CooldownCard>();//list of cards in the сooldown
    private int top = 36; //Top of the deck

    public void FillingPlayerStartPack()//did not consider the attitude
    {
        playerStartPack.Add(0, 9);
        playerStartPack.Add(1, 9);
        playerStartPack.Add(2, 9);
        playerStartPack.Add(3, 9);
    }
    void Awake()
    {
        
        FillingPlayerStartPack();
        deckCards = new GameObject[top];
        int t = 0;
        foreach (var v in playerStartPack.Keys)
        {
            
            for (int i = 0; i < playerStartPack[v]; i++)
            {
                deckCards[t] = cards[v];
                t++;
            }
        }
     
    }

    //Get card from top of the deck
    public GameObject GetCard() 
    {
        int r;
        r = Random.Range(0, top-1);
        GameObject temp = deckCards[r];
        for (int i=r;i<top-1;i++ )
        {
            deckCards[i] = deckCards[i + 1];
        }
        top--;
        return temp;
    }

    //Put card to the bottom of deck
    public void PutCard(GameObject oldCard)
    {
        //Array offset 1 element to the right
        GameObject last = deckCards[deckCards.Length - 1];
        for (int i = deckCards.Length - 2; i >= 0; i--)
        {
            deckCards[i + 1] = deckCards[i];
        }

        //Search prefab which equels oldCard
        foreach (GameObject c in cards)
        {
            if (c.GetComponent<Card>().nameC.Equals(oldCard.GetComponent<Card>().nameC))
            {
                deckCards[0] = c; //Equal prefab to the bottom of deck
            }
        }
        top++;

        Destroy(oldCard); //Destroy card on scene for optimization
    }

    public void cooldownPass()// decrease cooldown
    {
        for (var i = 0; i < cooldCards.Count; i++)
        {
            cooldCards[i].coolminus();
            if (cooldCards[i].coolpoint==0)
            {
                //return to the deck
            }

        }
    }

    public void cooldownManager(GameObject c)//processing of the card
    {
        if (c.GetComponent<Card>().cooldown>0)
        {
            CooldownCard car = new CooldownCard(c.GetComponent<Card>().cooldown, c);
            cooldCards.Add(car);
        }
        else if (c.GetComponent<Card>().cooldown == 0)
        {
            //return to the deck
        }
        else if (c.GetComponent<Card>().cooldown < 0)
        {
             //delete
        }

    }

}
