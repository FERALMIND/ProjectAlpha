using UnityEngine;
using System.Collections;

public class BehaviourEnemy : MonoBehaviour
{
    public Stats player;
    public GameObject moveBtn;
    public CardCanvas cardCanvas;
    public BotEnemyAI bot; //AI of bot
    public bool IsBot; //real or bot enemy

    private GameObject card;
    private int sumDamage = 0, sumHeal = 0, sumCost = 0, sumFreeze = 0; //Sum of card's stats

    //get the select card from bot or real enemy
    public void GetCard()
   {
        if (IsBot)
        {
            card = bot.ChooseCard(); //Choose card by AI
            if (sumCost + card.GetComponent<Card>().cost <= GetComponent<Stats>().curMP)
            {
                //Plus to final result
                sumDamage += card.GetComponent<Card>().damage;
                sumHeal += card.GetComponent<Card>().heal;
                sumCost += card.GetComponent<Card>().cost;
                sumFreeze += card.GetComponent<Card>().freezing;
            }
        }

    }

    private bool FindByName(string name)
    {
        return GameObject.Find(name)==null;
    }



    public void MakeStep() //Enemy make his step
    {
        if (!GetComponent<Stats>().IsFreeze()) //Pass step or no
            StartCoroutine(Step()); //Step
        else
        {
            StartCoroutine(PassStep()); //Pass
            GetComponent<Stats>().SetStartFreeze(); //After pass freezing equels 0
        }
    }

    private IEnumerator Step()
    {
        moveBtn.SetActive(false); //Move button off

        //Fake animations
        int random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();
        yield return new WaitForSeconds(5f);
        random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();


        int randomNumCards = Random.Range(0, 6);
        for(int i = 0; i < randomNumCards; i++)
            GetCard();

        player.CousDamage(sumDamage);
        player.PlusFreeze(sumFreeze);
        GetComponent<Stats>().UseProtect(sumHeal);
        GetComponent<Stats>().UseMP(sumCost);
        yield return new WaitForSeconds(2f);

        //Set player settings
        SetPlayerSettings();
    }

    private IEnumerator PassStep()
    {
        moveBtn.SetActive(false); //Move button off
        yield return new WaitForSeconds(5f); //Pause

        //Set player settings after step
        SetPlayerSettings();
    }

    private void SetPlayerSettings()
    {
        sumDamage = 0;
        sumHeal = 0;
        sumCost = 0;
        sumFreeze = 0;
        if (!player.IsFreeze())
        {
            moveBtn.GetComponent<MoveButton>().SetActive();
            cardCanvas.NewHandCards();
            moveBtn.SetActive(true);
            player.PluStepMana();
        }
        else
        {
            player.GetComponent<Stats>().SetStartFreeze();
            MakeStep();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "sphere")
        {
            Destroy(collision.gameObject);
        }
    }
}
