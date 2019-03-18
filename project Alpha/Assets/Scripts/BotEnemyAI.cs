//Script about enemy AI

using System.Collections;
using UnityEngine;

public class BotEnemyAI : MonoBehaviour
{

    public Stats player; //Player Stats
    public GameObject moveBtn; //Move Button
    public CardCanvas cardCanvas; //Canvas with all cards in the hand

    public void MakeStep() //Bot make his step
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


        //Fake cards
        int damage = Random.Range(0, 10);
        int protect = Random.Range(0, 5);
        player.CousDamage(damage);
        GetComponent<Stats>().UseProtect(protect);
        GetComponent<Stats>().UseMP(Random.Range(1, 10));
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

}
