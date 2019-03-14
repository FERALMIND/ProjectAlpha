using UnityEngine;

public class GameManager : MonoBehaviour
{

    public Card[] handCards;
    public MoveButton moveBtn;
    public CardCanvas cardCanvas;
    public short currentNum = -1;

    public Vector3[] vecEmptyCards = new Vector3[6];
    public int currentPosVec = 0;


    public void AddVecEmptyCards(Vector3 vec)
    {
        vecEmptyCards[currentPosVec] = vec;
        currentPosVec++;
    }

    public short GetCurrentNumOfCards()
    {
        return currentNum;
    }

    public void PlusCard()
    {
        currentNum++;
    }

    public void SetNullCards()
    {
        handCards = FindObjectsOfType<Card>();
        foreach (Card c in handCards)
            c.SetActive();
        moveBtn.sumDamage = 0;
        moveBtn.sumHeal = 0;
        moveBtn.sumCost = 0;
        moveBtn.sumFreeze = 0;
        currentNum = -1;

        GameObject[] cardsLast = GameObject.FindGameObjectsWithTag("Card");

        foreach(GameObject g in cardsLast)
        {
            cardCanvas.PutLastCards(g);
        }

        
        currentPosVec = 0;
    }
}
