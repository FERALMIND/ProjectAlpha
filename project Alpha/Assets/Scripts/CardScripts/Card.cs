//Script about card attributes and interaction

using UnityEngine;

public class Card : MonoBehaviour
{
    public MoveButton moveBtn;
    public GameProcessManager gameManager;
    public FlyingObjectSpawner flyingIceSpawner; //Spawner of shooting objects like spheres
    public FlyingObjectSpawner flyingCometSpawner; //Spawner of shooting objects like spheres
    public ElementalSpawnBehavior elemSpawn; 
    public DeckManager deckMan;
    public CardStats cardStat;
    public UntilCourse untilC;

    private void Start()
    {
        if (gameObject.tag != "enemyCards")
        {
            flyingIceSpawner = GameObject.Find("PlayerFlyingIceSpawner").GetComponent<FlyingObjectSpawner>();
            flyingCometSpawner = GameObject.Find("PlayerFlyingCometSpawner").GetComponent<FlyingObjectSpawner>();
            deckMan = GameObject.Find("CardsCanvas").GetComponent<DeckManager>();
            moveBtn = FindObjectOfType<MoveButton>();
            elemSpawn = FindObjectOfType<ElementalSpawnBehavior>();
        } else
        {
            deckMan = GameObject.Find("femUPlayerEnemy").GetComponent<DeckManager>();
        }
    }


    public void UseCard(Stats p, Stats e)
    {
        if (p.curMP - cardStat.cost >= 0)
        {
            //Animations
            ChooseAndPlayAnim(p, e);

            //Stats and effects
            PlusToFinalStats(p,e );
            //untilC.UntilCCheck(p,e);
            CheckEffects(p, e);

            //Processing card
            deckMan.SendCard(gameObject); 
        }

    }

    private void ChooseAndPlayAnim(Stats p, Stats e)
    {
        if(cardStat.name.Equals("flurry"))
        {
            p.GetComponent<AnimationsController>().MakeRangeAnim();
        } else if (cardStat.IsAttack) //If card for attack => attack anim 
            p.GetComponent<AnimationsController>().MakeDamageAnim();
        else p.GetComponent<AnimationsController>().MakeHealAnim();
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
        if (cardStat.name.Equals("frost armor"))
            p.invulnerability = true;
        if (cardStat.name.Equals("ice lance") && moveBtn.player.IsFreeze())
            e.CousDamage(3);
        if (cardStat.name.Equals("flurry"))
            for (int i = 0; i < 3; i++)
            {
                e.CousDamage(2);
                flyingIceSpawner.SpawnFlyingObject();
            }
        if (cardStat.name.Equals("mana potion"))
        {
            p.curMP += 5;
        }
        if (cardStat.name.Equals("blizzard"))
        {
            e.CousDamage(2);//then you may have to expand
        }
        if (cardStat.name.Equals("summon water elemental"))
        {
            elemSpawn.SpawnElemental(10, 10, 0);
        }
        if (cardStat.name.Equals("comet rain"))
            for (int i = 0; i < 5; i++)
            {
                e.CousDamage(2);
                e.PlusFreeze(1);
                flyingCometSpawner.SpawnFlyingObject();
            }
        if (cardStat.IsUntilCourse){
            untilC.UntilCAdd(cardStat.name);
        }

    }
}

