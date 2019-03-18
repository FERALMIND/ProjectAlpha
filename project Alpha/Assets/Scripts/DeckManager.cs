//Script about decks

using UnityEngine;

public class DeckManager : MonoBehaviour
{

    public GameObject[] cards; //Array of all cards
    public GameObject[] deckCards; //Deck of standart cards

    private int top = 36; //Top of the deck


    void Awake()
    {
        //Randomizing cards before Start()
        deckCards = new GameObject[top];
        for (int i = 0; i < top; i++)
        {
            int random = Random.Range(0, 4); //For only 4 cards
            deckCards[i] = cards[random];
        }
    }

    //Get card from top of the deck
    public GameObject GetCard() 
    {
        GameObject temp = deckCards[top-1];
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


}
