using UnityEngine;
using System.Collections;

public class BehaviourEnemy : MonoBehaviour
{
    public Stats player;
    public GameObject moveBtn;
    public CardCanvas cardCanvas;
    public GameObject card;
    public BotEnemyAI bot;
    public bool IsBot; //real or bot enemy
    //get the select card from bot or real enemy
   public void GetCard()
   {
        if (IsBot)
        {
            card = bot.ChooseCard();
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



        GetCard();

        player.CousDamage(card.GetComponent<Card>().damage);
        player.PlusFreeze(card.GetComponent<Card>().freezing);
        GetComponent<Stats>().UseProtect(card.GetComponent<Card>().heal);
        GetComponent<Stats>().UseMP(card.GetComponent<Card>().cost);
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
        moveBtn.GetComponent<MoveButton>().SetActive();
        cardCanvas.NewHandCards();
        moveBtn.SetActive(true);
        player.PlusRandMana();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
