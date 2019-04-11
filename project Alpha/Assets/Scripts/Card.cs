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
    }

    public void UseCard(Stats p, Stats e)
    {

        if (p.curMP - cardStat.cost >= 0)
        {
            //Animations
            if (cardStat.IsAttack) //If card for attack => attack anim 
                p.GetComponent<AnimationsController>().MakeDamageAnim();
            else p.GetComponent<AnimationsController>().MakeHealAnim();

            PlusToFinalStats(p,e );
            CheckEffects(p, e);

            deckMan.SendCard(gameObject);
            //gameManager.PlusCardInList(gameObject); //Processing card
            cardCanvas.AdPlaceToInst(gameObject.transform.localPosition); //Add vector to instantiate new
        }

    }
  
    private bool IsEnoughMana()
    {
        return (player.GetComponent<Stats>().curMP-cardStat.cost>=0);
    }

    private void PlusToFinalStats(Stats p, Stats e)
    {
        //Set plus to sumStats
        e.CousDamage(cardStat.damage);
        p.UseProtect(cardStat.heal);
        p.UseMP(cardStat.cost);
        e.PlusFreeze(cardStat.freezing);
    }

    private void CheckEffects(Stats p, Stats e)
    {
        //Some effects
        if (cardStat.name.Equals("invisibility"))
            p.invulnerability = true;
        if (cardStat.name.Equals("ice lance") && moveBtn.player.IsFreeze())
            e.CousDamage(3);
        if (cardStat.name.Equals("flurry"))
            for (int i = 0; i < 3; i++)
            {
                e.CousDamage(2);
                bullet.ThrowSphere();
            }
        if (cardStat.name.Equals("mana potion"))
        {
            p.curMP += 5;
        }
        if (cardStat.name.Equals("blizzard"))
        {
            e.CousDamage(2);//then you may have to expand
        }

    }
}

