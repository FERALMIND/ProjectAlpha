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

    //For animations
    private float startScale;
    private float startPosY;




    public void SetVisual()
    {
        cardStats = GetComponent<Card>().cardStat;
        nameCard.text = cardStats.name;
        discriptionCard.text = cardStats.discription;
        manaCard.text = cardStats.cost.ToString();
        typeCard.text = cardStats.cardClass.ToString();
        coolDownStat.text = cardStats.cooldown.ToString();
    }

}
