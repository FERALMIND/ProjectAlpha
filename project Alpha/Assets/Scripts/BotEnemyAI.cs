//Script about enemy AI

using UnityEngine;

public class BotEnemyAI : MonoBehaviour
{

    public Stats player; //Player Stats
    public GameObject moveBtn; //Move Button
    public CardCanvas cardCanvas; //Canvas with all cards in the hand
    public GameObject[] cards = new GameObject[6]; // array cards in hand
    public DeckManager deck;
    public int numCard=-1; //Card number in hand

    private void Start()
    {
        //Filling cards
        for(int i = 0; i< 6; i++)
        {
            cards[i] = deck.GetCard();
        }
    }

    //Choose type of card
    public GameObject ChooseCard()
    {
        if (player.curMP < 5 && player.curMP > 0 && SearchCard("Mana potion")!=-1 )
        {
            numCard = SearchCard("Mana potion");
        }
        else if (player.curHP < player.hp - 20)
        {
            numCard = ChooseProtect();
        }
        else numCard = ChooseAttack();
        if (numCard == -1) numCard = Random.Range(0, 6);
        return cards[numCard];

    }


    private int SearchCard(string name)
    {
        
        for(int i = 0; i < 6; i++)
        {

            if (cards[i].GetComponent<Card>().nameC == name)
            {
                return i;
            }
        }
        return -1;
    }
    //Choose card attack
    private int ChooseAttack() {
        for (int i = 0; i < 6; i++)
        {
            if (cards[i].GetComponent<Card>().IsAttack && player.curMP > cards[i].GetComponent<Card>().cost)
            {
                return i;
            }
        }
        return -1;
    }
    //Choose card protect
    private int ChooseProtect()
    {
        for (int i = 0; i < 6; i++)
        {
            if (!cards[i].GetComponent<Card>().IsAttack && player.curMP > cards[i].GetComponent<Card>().cost)
            {
                return i;
            }
        }
        return -1;
    }

}
