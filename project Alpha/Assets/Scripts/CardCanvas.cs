//Script about Canvas with all cards in the hand

using UnityEngine;

public class CardCanvas : MonoBehaviour
{
    public GameObject[] handCards; //Cards on the field (canvas' cards)

    private DeckManager deck;
    private bool IsStart; //Start game or no
    
    void Start()
    { 

        deck = GetComponent<DeckManager>();
        IsStart = true;
        NewHandCards(); //Start game with player's hand
    }

    public void NewHandCards()
    {
        for (int i = 0; i < handCards.Length; i++)
        {
            if (IsStart)
            {
                handCards[i].GetComponent<Card>().cardStat = deck.GetCard(); //Get card from the deck
                handCards[i].GetComponent<CardVisual>().SetVisual(); //Set visual part of card
            }
            else
            {
                if (!handCards[i].GetComponentInChildren<Canvas>().enabled) //If card off (has used)
                {
                    //handCards[i].GetComponent<Card>().cardStat = deck.GetCard(); //Get card from the deck
                    handCards[i].GetComponentInChildren<RectTransform>().localPosition = Vector3.zero; //Set start position of the card
                    //handCards[i].GetComponent<CardVisual>().SetVisual(); //Set visual part of card
                    //handCards[i].GetComponentInChildren<Canvas>().enabled = true; //Set card to visible
                }
            }
        }
        IsStart = false;
    }

}
