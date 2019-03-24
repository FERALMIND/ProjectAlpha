using UnityEngine;
using UnityEngine.UI;


public class MoveButton : MonoBehaviour
{
    public int sumDamage = 0, sumHeal = 0, sumCost = 0, sumFreeze = 0; //Sum of stats

    public GameManager gameManager;
    public BotEnemyAI enemyAI;
    public Stats enemy; //Enemy on the field
    public Stats player; //Enemy on the field
    public GameObject[] cards;
    public DeckManager deck;
    
    public void MoveButtunClick()
    {
        if (!player.GetComponent<Stats>().IsFreeze())
        {
            //Set off all cards
            cards = GameObject.FindGameObjectsWithTag("Card");
            foreach(GameObject c in cards)
            {
                c.GetComponent<Image>().enabled = false;
                c.GetComponent<Button>().enabled = false;
            }


            //Change stats of player and enemy
            enemy.CousDamage(sumDamage);
            enemy.PlusFreeze(sumFreeze);
            player.UseProtect(sumHeal);
            
            player.UseMP(sumCost);
            //Reset values
            sumDamage = 0;
            sumHeal = 0;
            sumCost = 0;
            sumFreeze = 0;
            gameManager.SetNullCards(); //Set null cards for player

            //Start enemy Behavior
            enemy.PlusRandMana();
            enemyAI.MakeStep();
        }
        else
        {
            GetComponent<Stats>().SetStartFreeze();
            enemyAI.MakeStep();
        }

        deck.cooldownPass(); //cooldown--
    }

    public void SetActive() {
        cards = GameObject.FindGameObjectsWithTag("Card");
        foreach (GameObject c in cards)
        {
            c.GetComponent<Image>().enabled = true;
            c.GetComponent<Button>().enabled = true;
        }

    }
}
