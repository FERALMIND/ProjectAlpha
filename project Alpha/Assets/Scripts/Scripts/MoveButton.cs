using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MoveButton : MonoBehaviour
{
  
    public GameProcessManager gameManager;
    public BehaviourEnemy enemyAI;
    public Stats enemy; //Enemy on the field
    public Stats player; //Enemy on the field
    public GameObject[] cards;
    public DeckManager deck;
    
    public void MoveButtunClick()
    {
        AudioControl.PlaySound("ChangeTurnSound");
        if (!player.GetComponent<Stats>().IsFreeze())
        {
            //Set off all cards
            cards = GameObject.FindGameObjectsWithTag("Card");
            foreach(GameObject c in cards)
            {
                c.GetComponent<Image>().enabled = false;
                c.GetComponent<Button>().enabled = false;
            }
                                           
            //gameManager.SetNullCards(); //Set null cards for player

            //Start enemy Behavior
            enemy.PluStepMana();
            enemyAI.MakeStep();
        }
        else
        {
            player.GetComponent<Stats>().SetStartFreeze();
            enemyAI.MakeStep();
        }
        GameProcessManager.SetStartTime();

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
