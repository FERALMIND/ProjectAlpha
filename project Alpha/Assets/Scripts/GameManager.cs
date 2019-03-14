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
            c.SetActive();

        GameObject[] cardsLast = GameObject.FindGameObjectsWithTag("Card");

        //All left cards mix to the deck
        foreach(GameObject g in cardsLast)
        {
            deck.PutCard(g);
        }
    }
}
