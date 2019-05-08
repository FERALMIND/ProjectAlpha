//Script about Canvas with all cards in the hand

using System.Collections.Generic;
using UnityEngine;

public class CardCanvas : MonoBehaviour
{
    private List<GameObject> handCards; //Cards on the field (canvas' cards)
    public GameObject cardTemplate;
    public Transform startPosForC;

    private DeckManager deck;
    private bool IsStart; //Start game or no
    
    void Start()
    {
        handCards = new List<GameObject>();
        Vector3 positionCard = startPosForC.localPosition;
        for (int i = 0; i < 6; i++)
        {
            handCards.Add(Instantiate(cardTemplate, positionCard, Quaternion.identity));
            handCards[i].transform.SetParent(gameObject.transform, false);
            positionCard.x += 120;
        }
        deck = GetComponent<DeckManager>();
        IsStart = true;
        NewHandCards(); //Start game with player's hand

    }

    public void NewHandCards()
    {
        for (int i = 0; i < handCards.Count; i++)
        {
            if (IsStart)
            {
                handCards[i].GetComponent<Card>().cardStat = deck.GetCard(); //Get card from the deck
                handCards[i].GetComponent<CardVisual>().SetVisual(handCards.Count, i); //Set visual part of card
            }
            else
            {
                if (!handCards[i].GetComponentInChildren<Canvas>().enabled) //If card off (has used)
                {
                    handCards[i].GetComponent<Card>().cardStat = deck.GetCard(); //Get card from the deck
                    handCards[i].GetComponentInChildren<RectTransform>().localPosition = Vector3.zero; //Set start position of the card
                    handCards[i].GetComponent<CardVisual>().SetVisual(handCards.Count, i); //Set visual part of card
                    handCards[i].GetComponentInChildren<Canvas>().enabled = true; //Set card to visible
                }
            }
        }
        IsStart = false;
    }

}
