using UnityEngine;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour
{

    public CardStats cardStats; //Asset with values of cards


    //Objects of card
    public Text nameCard;
    public Text discriptionCard;
    public Text manaCard;
    public Text typeCard;
    public Text coolDownStat;

    public float rotateDegree;
    public float upY;

    //Rotate
    public int numberOfCards;
    public int cardNum;

    public float MoveY = 0.05f;

    private void Awake()
    {
        transform.eulerAngles = new Vector3(0, 0, StartTwist());

        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + ChangeStartY(), transform.localPosition.z);
    }

    public void SetVisual(int numOfC, int cNum)
    {
        numberOfCards = numOfC;
        cardNum = cNum;
        /*cardStats = GetComponent<Card>().cardStat;
        nameCard.text = cardStats.name;
        discriptionCard.text = cardStats.discription;
        manaCard.text = cardStats.cost.ToString();
        typeCard.text = cardStats.cardClass.ToString();
        coolDownStat.text = cardStats.cooldown.ToString();*/

        transform.eulerAngles = new Vector3(0, 0, StartTwist());

        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + ChangeStartY(), transform.localPosition.z);

        if (numberOfCards != 0) RotateCards();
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
