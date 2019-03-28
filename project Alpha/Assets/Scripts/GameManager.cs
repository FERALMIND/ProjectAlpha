//Script about Game manager

using UnityEngine;

public class GameManager : MonoBehaviour
{

    private Card[] handCards; //Cards on the hand
    public MoveButton moveBtn;
    public DeckManager deck;

    //Set Start settings
    public void SetNullCards()
    {
        handCards = FindObjectsOfType<Card>();
        foreach (Card c in handCards)
            c.SetCardsActive(true);
    }

    public void PlusCardInList(GameObject card)
    {
        deck.SendCard(card); //Send card to one of decks
    }
}
