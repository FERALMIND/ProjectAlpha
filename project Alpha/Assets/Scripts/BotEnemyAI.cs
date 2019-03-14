using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BotEnemyAI : MonoBehaviour
{

    public Stats player; //Enemy on the field
    public GameObject moveBtn; //Enemy on the field
    public CardCanvas cardCanvas; //Enemy on the field

    public void MakeStep() //Bot make his step
    {
        if (!GetComponent<Stats>().IsFreeze()) //Pass step or no
            StartCoroutine(Step());
        else
        {
            StartCoroutine(PassStep());
            GetComponent<Stats>().SetStartFreeze();
        }

    }

    private IEnumerator Step()
    {
        int random = Random.Range(0, 2);
        moveBtn.SetActive(false);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();
        yield return new WaitForSeconds(5f);
        int damage = Random.Range(0, 10);
        int protect = Random.Range(0, 5);

        random = Random.Range(0, 2);
        if (random == 0) GetComponent<AnimationsController>().MakeDamageAnim();
        if (random == 1) GetComponent<AnimationsController>().MakeHealAnim();

        player.CousDamage(damage);
        GetComponent<Stats>().UseProtect(protect);
        GetComponent<Stats>().UseMP(Random.Range(1, 10));
        yield return new WaitForSeconds(2f);
        moveBtn.SetActive(true);

        moveBtn.GetComponent<MoveButton>().SetActive();
        cardCanvas.NewHandCards();

    }

    private IEnumerator PassStep()
    {
        moveBtn.SetActive(false);
        yield return new WaitForSeconds(5f);

        moveBtn.GetComponent<MoveButton>().SetActive();
        cardCanvas.NewHandCards();
        moveBtn.SetActive(true);

    }

}
