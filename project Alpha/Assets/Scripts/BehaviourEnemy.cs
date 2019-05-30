using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class BehaviourEnemy : MonoBehaviour
{
    public Stats player;
    public GameObject moveBtn;
    public CardCanvas cardCanvas;
    public BotEnemyAI bot; //AI of bot
    public bool IsBot; //real or bot enemy

    private Card card;
    

    //get the select card from bot or real enemy
    public IEnumerator GetCard()
   {
        moveBtn.GetComponent<MoveButton>().GetComponent<Button>().interactable = false; //Move button off

        if (IsBot)
         {
            int randomNumCards = Random.Range(1, 6);
            int i=0;
            int choosenCard = bot.ChooseCard();
            while (i < randomNumCards && choosenCard != -1)
            {
                card = bot.cards[choosenCard];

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
        Debug.Log(card.name);
        //Fake animations
        /*
        int random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();
        if (random == 2) GetComponent<AnimationsController>().MakeRangeAnim();
        yield return new WaitForSeconds(5f);
        random = Random.Range(0, 3);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();
        if (random == 2) GetComponent<AnimationsController>().MakeRangeAnim();
        */
        yield return new WaitForSeconds(5f);
        card.UseCard(GetComponent<Stats>(), player); //Enemy use choosing card into player (enemyStats, playerStats)
    }

    private IEnumerator PassStep()
    {
        moveBtn.GetComponent<MoveButton>().GetComponent<Button>().interactable = false; //Move button off
        yield return new WaitForSeconds(5f); //Pause

        //Set player settings after step
        SetPlayerSettings();
    }

    private void SetPlayerSettings()
    {
        GameProcessManager.SetStartTime();
        if (!player.IsFreeze())
        {            
            moveBtn.GetComponent<MoveButton>().SetActive();
            cardCanvas.NewHandCards();
            AudioControl.PlaySound("ChangeTurnSound");
            float elapsed = 0.0f, duration = 0.5f;
            while (moveBtn.transform.rotation.eulerAngles.y < 360 && elapsed < duration)
            {
                moveBtn.transform.Rotate(Vector3.up * (elapsed/duration * Time.deltaTime));
                elapsed += Time.deltaTime;
            }
            moveBtn.GetComponent<MoveButton>().GetComponent<Button>().interactable = true;
            player.PluStepMana();
        }
        else
        {
            player.SetStartFreeze();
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
