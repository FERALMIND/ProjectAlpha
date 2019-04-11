//Script about decks

using System.Collections.Generic;
using UnityEngine;

public class CooldownCard //card and сooldown points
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

    public GameObject cardTemplate;
    public CardStats[] cards; //Array of all types of cards
    public CardStats[] deckCards; //Deck of game cards 
    public Dictionary<string, int> playerStartPack = new Dictionary<string, int>();// number of cards and name card
    public List<CooldownCard> cooldCards = new List<CooldownCard>();//list of cards in the сooldown
    public List<GameObject> resetCard = new List<GameObject>();
    public int top = 36; //Top of the deck, pick up cards from here

    public void FillingPlayerStartPack()//did not consider the attitude
    {
        playerStartPack.Add("flurry",9);
        playerStartPack.Add("frost bolt", 9);
        playerStartPack.Add("heal potion", 9);
        playerStartPack.Add("invisibility", 4);
        playerStartPack.Add("ice lance", 5);
        
    }
    void Awake()
    {
        
        FillingPlayerStartPack();
        deckCards = new CardStats[top];

        int t = 0;
        foreach (var v in playerStartPack.Keys)
        {
            
            for (int i = 0; i < playerStartPack[v]; i++)
            {
                foreach (CardStats c in cards)
                {
                    if (c.name.Equals(v))
                    {
                        deckCards[t] = c;
                    }
                }
                t++;
            }
        }
        
       
        

        
        for (int i = deckCards.Length - 1; i >= 1; i--)//random o cards
        {
            int j = Random.Range(0, i + 1);

            CardStats tmp = deckCards[j];
            deckCards[j] = deckCards[i];
            deckCards[i] = tmp;
        }
        


    }

    //Get card from top of the deck
    public CardStats GetCard() 
    {
        CardStats temp = deckCards[top-1];
        deckCards[top - 1] = null;
        top--;
        return temp;
    }

    //Put card to the bottom of deck
    public void PutCard(GameObject oldCard)
    {
        //Array offset 1 element to the right
        for (int i = deckCards.Length - 2; i >= 0; i--)
        {
            deckCards[i + 1] = deckCards[i];
        }

        //Search prefab which equels oldCard
        foreach (CardStats c in cards)
        {
            if (c.name.Equals(oldCard.GetComponent<Card>().cardStat.name))
            {
                deckCards[0] = c; //Equal prefab to the bottom of deck
            }
        }
        top++;
    }

    public void cooldownPass()// decrease cooldown
    {
        
        for (var i = 0; i < cooldCards.Count; i++)
        {
            cooldCards[i].coolminus();
            
            if (cooldCards[i].coolpoint==0)
            {
                PutCard(cooldCards[i].coolcard); //Card to the bottom of the deck
                Debug.Log(cooldCards[i].coolcard.name + " (card) return from the cd");
                //return to the deck
            }

        }
    }

    public void SendCard(GameObject c)//processing of the card
    {
        if (c.GetComponent<Card>().cardStat.cooldown >0) //If card has cd
        {
            GameObject temp = cardTemplate;
            foreach (CardStats ca in cards)
            {
                if (ca.name.Equals(c.GetComponent<Card>().cardStat.name))
                {
                    temp.GetComponent<Card>().cardStat = ca;
                }
            }
            CooldownCard car = new CooldownCard(temp.GetComponent< Card>().cardStat.cooldown, temp);
            cooldCards.Add(car);
            Debug.Log(temp.name + " (card) go to the cd");
        }
        else if (c.GetComponent<Card>().cardStat.cooldown == 0) 
        {
            PutCard(c); //Put card to the bottom
            Debug.Log(c.name + " (card) go to the bottom");
            //Without cd return to the deck
        }
        else if (c.GetComponent<Card>().cardStat.cooldown < 0)
        {
            Debug.Log(c.name +  " (card) left from the game");
            resetCard.Add(c);
            //left the game
        }

    }

}
