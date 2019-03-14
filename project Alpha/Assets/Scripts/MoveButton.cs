using UnityEngine;
using UnityEngine.UI;


public class MoveButton : MonoBehaviour
{
    public int sumDamage = 0, sumHeal = 0, sumCost = 0, sumFreeze = 0;

    public GameManager gameManager;
    public BotEnemyAI enemyAI;
    public Stats enemy; //Enemy on the field
    public Stats player; //Enemy on the field

    public GameObject[] cards;




    
    public void MoveButtunClick()
    {
        if (!player.GetComponent<Stats>().IsFreeze())
        {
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

            

            enemyAI.MakeStep();
        }
        else
        {
            GetComponent<Stats>().SetStartFreeze();
            enemyAI.MakeStep();
        }





        //pass character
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
