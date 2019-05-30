using UnityEngine;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour
{

    public CardStats cardStats; //Asset with values of cards

    public Sprite cardS_C; //spell
    public Sprite cardS_R; //spell
    public Sprite cardS_E; //spell
    public Sprite cardS_L; //spell

    public Sprite cardI_C; //Item
    public Sprite cardI_R; //Item
    public Sprite cardI_E; //Item
    public Sprite cardI_L; //Item

    public Sprite cardC_C; //Consumable
    public Sprite cardC_R; //Consumable
    public Sprite cardC_E; //Consumable
    public Sprite cardC_L; //Consumable

    public Sprite cardRare_C; 
    public Sprite cardRare_R; 
    public Sprite cardRare_E; 
    public Sprite cardRare_L; 

    public Image cardFrontSide;
    public Image cardRare;

    public Sprite cardCIcon; //Consumable
    public Sprite cardIIcon; //Item
    public Sprite cardSIcon; //Spell

    public Image cardIcon;
    public Image cardPortrait;

    //Objects of card
    public Text nameCard;
    public Text discriptionCard;
    public Text manaCard;
    public Text typeCard;
    public Text coolDownStat;

    public Text manaTip;
    public Text cdTip;
    public GameObject freezingTip;

    public float rotateDegree;
    public float upY;

    //Rotate
    public int numberOfCards;
    public int cardNum;

    public float MoveY = 0.05f;

    private const string NO_CD_TEXT = "После того, как вы разыграли эту карту, она сгорит. Это значит, что вы больше не сможете ее использовать в этом матче."; 
    private const string SOME_CD_START_TEXT = "После того, как вы разыграли эту карту, её нельзя будет использовать на протяжении "; 
    private const string SOME_CD_END_TEXT = " ходов."; 
    private const string MANA_COST_START_TEXT = "Чтобы разыграть эту карту вам необходимо "; 
    private const string MANA_COST_END_TEXT = " кристаллов маны."; 

    private void Awake()
    {
        if (gameObject.tag != "CollectionCards")
        {
            transform.eulerAngles = new Vector3(0, 0, StartTwist());

            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + ChangeStartY(), transform.localPosition.z);
        } else
        {
            SetCardFrontSide();
            nameCard.text = cardStats.name;
            discriptionCard.text = cardStats.discription;
            manaCard.text = cardStats.cost.ToString();
            if (cardStats.cooldown.ToString().Equals("-1"))
            {
                coolDownStat.text = "X"; //No cooldown
                cdTip.text = NO_CD_TEXT;
            }
            else {
                coolDownStat.text = cardStats.cooldown.ToString();
                cdTip.text = SOME_CD_START_TEXT + cardStats.cooldown.ToString() + SOME_CD_END_TEXT;
            }
            manaTip.text = MANA_COST_START_TEXT + cardStats.cooldown.ToString() + MANA_COST_END_TEXT;


        }


    }

    private void SetCardFrontSide()
    {
        switch (cardStats.cardClass.ToString())
        {
            case "Item":
                switch (cardStats.cardRarity.ToString())
                {
                    case "Common":
                        cardFrontSide.overrideSprite = cardI_C;
                        break;
                    case "Rare":
                        cardFrontSide.overrideSprite = cardI_R;
                        break;
                    case "Epic":
                        cardFrontSide.overrideSprite = cardI_E;
                        break;
                    case "Legendary":
                        cardFrontSide.overrideSprite = cardI_L;
                        break;
                }
                cardIcon.overrideSprite = cardIIcon;
                break;
            case "Spell":
                switch (cardStats.cardRarity.ToString())
                {
                    case "Common":
                        cardFrontSide.overrideSprite = cardS_C;
                        break;
                    case "Rare":
                        cardFrontSide.overrideSprite = cardS_R;
                        break;
                    case "Epic":
                        cardFrontSide.overrideSprite = cardS_E;
                        break;
                    case "Legendary":
                        cardFrontSide.overrideSprite = cardS_L;
                        break;
                }
                cardIcon.overrideSprite = cardSIcon;
                break;
            case "Consumable":
                switch (cardStats.cardRarity.ToString())
                {
                    case "Standart":
                        cardFrontSide.overrideSprite = cardC_C;
                        break;
                    case "Rare":
                        cardFrontSide.overrideSprite = cardC_R;
                        break;
                    case "Epic":
                        cardFrontSide.overrideSprite = cardC_E;
                        break;
                    case "Legendary":
                        cardFrontSide.overrideSprite = cardC_L;
                        break;
                }
                cardIcon.overrideSprite = cardCIcon;
                break;
        }
    }

    public void SetVisual(int numOfC, int cNum)
    {
        numberOfCards = numOfC;
        cardNum = cNum;
        cardStats = GetComponent<Card>().cardStat;
        nameCard.text = cardStats.name;
        discriptionCard.text = cardStats.discription;
        manaCard.text = cardStats.cost.ToString();

        if (cardStats.cardSprite != null)
        {
            cardPortrait.overrideSprite = cardStats.cardSprite;
            cardPortrait.enabled = true;
        }

        if (cardStats.cooldown.ToString().Equals("-1"))
        {
            coolDownStat.text = "X"; //No cooldown
        } else coolDownStat.text = cardStats.cooldown.ToString();

        transform.eulerAngles = new Vector3(0, 0, StartTwist());

        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + ChangeStartY(), transform.localPosition.z);
        SetCardFrontSide();
        if (numberOfCards != 0) RotateCards();

        if (cardStats.cooldown.ToString().Equals("-1"))
        {
            cdTip.text = NO_CD_TEXT;
        }
        else
        {
            cdTip.text = SOME_CD_START_TEXT + cardStats.cooldown.ToString() + SOME_CD_END_TEXT;
        }
        manaTip.text = MANA_COST_START_TEXT + cardStats.cost.ToString() + MANA_COST_END_TEXT;

        if (cardStats.freezing == 0)
        {
            freezingTip.tag = "NotShow";
        }

        switch (cardStats.cardRarity.ToString())
        {
            case "Standart":
                cardRare.overrideSprite = cardRare_C;
                break;
            case "Rare":
                cardRare.overrideSprite = cardRare_R;
                break;
            case "Epic":
                cardRare.overrideSprite = cardRare_E;
                break;
            case "Legendary":
                cardRare.overrideSprite = cardRare_L;
                break;
        }
    }

    //Rotate cards like in hands
    public void RotateCards()
    {
        float endTwist = 0f;
        float twistPerCard = 0f;
        float totalTwist = 0f;
        totalTwist = transform.eulerAngles.z * 2;
        twistPerCard = totalTwist / (numberOfCards-1); //Twist for each of card
        
        endTwist = -1f * (twistPerCard * cardNum);
        transform.Rotate(0f, 0f, endTwist);

    }

    //Calculate start angle
    private float StartTwist()
    {
        float twist = 0f;
        for(int i = 1; i < numberOfCards; i++)
        {
            twist += 5;
        }
        return twist;
    }

    //Change y like parabola
    private float ChangeStartY()
    {
        int x = 0;

        if (cardNum == 0)
        {
            x = (numberOfCards - 1) * -1;
        } else if(cardNum > 0)
        {
            x = (numberOfCards - 1) * -1;
            for (int i = 0; i < cardNum; i++)
                x += 2;
        }
        float y = -1f * Mathf.Pow(x, 2) * 2f;

        return y;
    }

}
