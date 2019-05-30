using UnityEngine;
using UnityEngine.UI;

public class MenuCollectionManager : MonoBehaviour
{

    public CardVisual cardsVisual;
    public CardStats cardStats;

    public Text curNumTxt;

    public int num = 0;

    private void Start()
    {
        cardsVisual = GetComponent<CardVisual>();
        cardStats = cardsVisual.cardStats;
        //cardsVisual.SetVisual(0, 0);
    }

    public void DecreaseCard()
    {
        AudioControl.PlaySound("ButtonSound");
        if(num > 0) num--;
        curNumTxt.text = num.ToString();
        SendCards();
    }

    public void IncreaseCard()
    {
        AudioControl.PlaySound("ButtonSound");
        num++;
        curNumTxt.text = num.ToString();
        SendCards();
    }


    public void SendCards()
    {
        CollectionManager.AddCards(cardStats.name, num);
    }
}
