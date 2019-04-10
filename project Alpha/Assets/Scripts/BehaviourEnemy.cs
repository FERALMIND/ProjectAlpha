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
    

    //get the select card from bot or real enemy
    public IEnumerator GetCard()
   {
 
        moveBtn.SetActive(false); //Move button off

        if (IsBot)
         {
            int randomNumCards = Random.Range(0, 6);
            int i=0;
            while (i < randomNumCards && bot.ChooseCard()!=-1)
            {
                card = bot.cards[bot.ChooseCard()];

                StartCoroutine(Step());
                i++;
            }

        }
        yield return new WaitForSeconds(5f);
        SetPlayerSettings();
    }

    public void MakeStep() //Enemy make his step
    {
        if (!GetComponent<Stats>().IsFreeze()) //Pass step or no
            StartCoroutine(GetCard()); //Step
        else
        {
            StartCoroutine(PassStep()); //Pass
            GetComponent<Stats>().SetStartFreeze(); //After pass freezing equels 0
        }
    }

    private IEnumerator Step()
    {
        

        //Fake animations
        int random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();
        yield return new WaitForSeconds(5f);
        random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();

        player.CousDamage(card.GetComponent<Card>().cardStat.damage);
        player.PlusFreeze(card.GetComponent<Card>().cardStat.freezing);

        GetComponent<Stats>().UseProtect(card.GetComponent<Card>().cardStat.heal);
        GetComponent<Stats>().UseMP(card.GetComponent<Card>().cardStat.cost);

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
