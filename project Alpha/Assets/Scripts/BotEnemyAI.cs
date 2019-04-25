//Script about enemy AI

using UnityEngine;

public class BotEnemyAI : MonoBehaviour
{

    public Stats characterStats; //Player Stats
    public Card[] cards = new Card[6]; // array cards in hand
    public DeckManager deck;
    public int numCard=-1; //Card number in hand

    private void Start()
    {
        //Filling cards
        for (int i = 0; i < 6; i++)
        {
            cards[i].cardStat = deck.GetCard();
        }
    }

    //Choose type of card
    public int ChooseCard()
    {
        /*if (player.curMP < 5 && player.curMP > 0)
        {
            numCard = SearchCard("Mana potion");
        }
        else */if (characterStats.curHP < characterStats.hp - 20)
        {
            numCard = ChooseProtect();
        }
        else numCard = ChooseAttack();
        if (numCard == -1) numCard = Random.Range(-1, 6);
        return numCard;

    }

    /*private int ChooseMP()
    {
        for (int i = 0; i < 6; i++)
        {
            if (cards[i].GetComponent<Card>().p > 0 && player.curMP > cards[i].GetComponent<Card>().cost)
            {
                return i;
            }
        }
        return -1;
    }*/
    //Choose card attack
    private int ChooseAttack() {
        int random = Random.Range(0, 2);
        int card_num = -1;
        for (int i = 0; i < 6; i++)
        {
            if (cards[i].cardStat.damage>0 && GetComponent<Stats>().curMP > cards[i].cardStat.cost && random ==0)
            {
                if (card_num == -1)
                {
                    card_num = i;
                }
                if (card_num != -1 && (cards[card_num].cardStat.cost<= cards[i].cardStat.cost || cards[card_num].cardStat.damage >= cards[i].cardStat.damage))
                {
                    card_num = i;
                }
                return i;
            }
            if (cards[i].cardStat.freezing > 0 && GetComponent<Stats>().curMP > cards[i].cardStat.cost && random == 1)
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
            if (cards[i].cardStat.heal >0 && GetComponent<Stats>().curMP > cards[i].cardStat.cost)
            {
                return i;
            }
        }
        return -1;
    }

}
