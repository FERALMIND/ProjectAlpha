//Script about card attributes and interaction

using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int damage, heal, cost, freezing, cooldown; //Stats of card
    public string nameC = ""; //Name of card
    public bool IsAttack;
   
    private GameObject player;
    private MoveButton moveBtn;
    private GameManager gameManager;
    private CardCanvas cardCanvas;
    private BulletBehavior bullet;


    void Start()
    {
        player = GameObject.Find("femUPlayer");
        bullet = FindObjectOfType<BulletBehavior>();
        moveBtn = FindObjectOfType<MoveButton>();
        gameManager = FindObjectOfType<GameManager>();
        cardCanvas = FindObjectOfType<CardCanvas>();
        // Set stats text on card
        GetComponentInChildren<Text>().text = nameC;
    }

    public void CardClick()
    {

        if (IsEnoughMana())
        {
            //Animations
            if (IsAttack) //If card for attack => attack anim 
                player.GetComponent<AnimationsController>().MakeDamageAnim();
            else player.GetComponent<AnimationsController>().MakeHealAnim();

            PlusToFinalStats();
            CheckEffects();

            //Set card to not active
            SetCardsActive(false);

            gameManager.PlusCardInList(gameObject); //Processing card
            cardCanvas.AdPlaceToInst(gameObject.transform.localPosition); //Add vector to instantiate new
        }

    }

    public void SetCardsActive(bool active)
    {
        if (active)
        {
            GetComponent<Image>().enabled = true;
            GetComponent<Button>().interactable = true;
            GetComponentInChildren<Text>().enabled = true;
        } else
        {
            GetComponent<Image>().enabled = false;
            GetComponent<Button>().interactable = false;
            GetComponentInChildren<Text>().enabled = false;
        }
    }

    private void SetDisable()
    {

    }

    private bool IsEnoughMana()
    {
        return (moveBtn.sumCost + cost <= player.GetComponent<Stats>().curMP);
    }

    private void PlusToFinalStats()
    {
        //Set plus to sumStats
        moveBtn.sumDamage += damage;
        moveBtn.sumHeal += heal;
        moveBtn.sumCost += cost;
        moveBtn.sumFreeze += freezing;
    }

    private void CheckEffects()
    {
        //Some effects
        if (nameC.Equals("invisibility"))
            moveBtn.player.invulnerability = true;
        if (nameC.Equals("ice lance") && moveBtn.player.IsFreeze())
            moveBtn.sumDamage += 2;
        if (nameC.Equals("flurry"))
            bullet.ThrowSphere();
    }
}

