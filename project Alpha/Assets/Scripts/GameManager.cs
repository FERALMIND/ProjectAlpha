//Script about Game manager

using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    private Card[] handCards; //Cards on the hand
    public MoveButton moveBtn;
    public DeckManager deck;
    public Text gameTime;

    private float currentTime;

    private void Update()
    {
        currentTime += Time.deltaTime;
        int time = (int)currentTime/60;
        int seconds = (int)currentTime%60;
        gameTime.text = (time.ToString() + ":" + seconds);
    }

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
