using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{

    public GameObject[] cards; //Array of all cards

    public GameObject[] deckCards; //Deck of standart cards
    private int top = 36;


    void Awake()
    {
        deckCards = new GameObject[top];
        for (int i = 0; i < top; i++)
        {
            int random = Random.Range(0, 4);
            deckCards[i] = cards[random];
        }


    }

    //Get catd from top of deck
    public GameObject GetCard() 
    {
        GameObject temp = deckCards[top-1];
        top--;
        return temp;
    }

    public void PutCard(GameObject oldCard)
    {
        GameObject last = deckCards[deckCards.Length - 1];

        for (int i = deckCards.Length - 2; i >= 0; i--)
        {
            deckCards[i + 1] = deckCards[i];
        }

        foreach (GameObject c in cards)
        {
            if (c.GetComponent<Card>().nameC.Equals(oldCard.GetComponent<Card>().nameC))
            {
                deckCards[0] = c;
            }
        }
        top++;
        Destroy(oldCard);
    }


}
