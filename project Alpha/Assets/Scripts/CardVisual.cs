using UnityEngine;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour
{

    public CardStats cardStats; //Asset with values of cards

    //public MeshFilter cardModel; //Model of card

    //Objects of card
    public Text nameCard;
    public Text discriptionCard;
    public Text manaCard;
    public Text typeCard;
    public Text coolDownStat;

    public void SetVisual()
    {
        cardStats = GetComponent<Card>().cardStat;
        nameCard.text = cardStats.name;
        discriptionCard.text = cardStats.discription;
        manaCard.text = cardStats.cost.ToString();
        typeCard.text = cardStats.cardClass.ToString();
        coolDownStat.text = cardStats.cooldown.ToString();
        //cardModel.mesh = cardStats.cardModel;
    }

}
