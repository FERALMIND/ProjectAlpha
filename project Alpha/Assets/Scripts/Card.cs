//Script about card attributes and interaction

using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    //public int damage, heal, cost, freezing, cooldown; //Stats of card
    //public string nameC = ""; //Name of card
    //public bool IsAttack;
   
    private GameObject player;
    private MoveButton moveBtn;
    private GameManager gameManager;
    private CardCanvas cardCanvas;
    private BulletBehavior bullet;
    private DeckManager deckMan;
    public CardStats cardStat;

    void Start()
    {
        player = GameObject.Find("femUPlayer");
        bullet = FindObjectOfType<BulletBehavior>();
        moveBtn = FindObjectOfType<MoveButton>();
        gameManager = FindObjectOfType<GameManager>();
        cardCanvas = FindObjectOfType<CardCanvas>();
        deckMan= FindObjectOfType<DeckManager>();
        cardStat= FindObjectOfType<CardStats>();
        // Set stats text on card
        GetComponentInChildren<Text>().text = cardStat.nameC;
    }

    public void CardClick(GameObject p, GameObject e)
    {

        if (p.GetComponent<Stats>().curMP - cardStat.cost >= 0)
        {
            //Animations
            if (cardStat.IsAttack) //If card for attack => attack anim 
                p.GetComponent<AnimationsController>().MakeDamageAnim();
            else p.GetComponent<AnimationsController>().MakeHealAnim();

            PlusToFinalStats(p,e );
            CheckEffects(p, e);

            //Set card to not active
            SetCardsActive(false);

            deckMan.SendCard(gameObject);
            //gameManager.PlusCardInList(gameObject); //Processing card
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

  
    private bool IsEnoughMana()
    {
        return (player.GetComponent<Stats>().curMP-cardStat.cost>=0);
    }

    private void PlusToFinalStats(GameObject p, GameObject e)
    {
        //Set plus to sumStats
        e.GetComponent<Stats>().CousDamage(cardStat.damage);
        p.GetComponent<Stats>().UseProtect(cardStat.heal);
        p.GetComponent<Stats>().UseMP(cardStat.cost);
        e.GetComponent<Stats>().PlusFreeze(cardStat.freezing);
    }

    private void CheckEffects(GameObject p, GameObject e)
    {
        //Some effects
        if (cardStat.nameC.Equals("invisibility"))
            p.GetComponent<Stats>().invulnerability = true;
        if (cardStat.nameC.Equals("ice lance") && moveBtn.player.IsFreeze())
            e.GetComponent<Stats>().CousDamage(3);
        if (cardStat.nameC.Equals("flurry"))
            for (int i = 0; i < 3; i++)
            {
                e.GetComponent<Stats>().CousDamage(2);
                bullet.ThrowSphere();
            }
        if (cardStat.nameC.Equals("mana potion"))
        {
            p.GetComponent<Stats>().curMP += 5;
        }
        if (cardStat.nameC.Equals("blizzard"))
        {
            e.GetComponent<Stats>().CousDamage(2);//then you may have to expand
        }

    }
}

