//Script about Canvas with all cards in the hand

using UnityEngine;

public class CardCanvas : MonoBehaviour
{
    public GameObject[] handCards;

    private DeckManager deck;
    private Vector3[] placesToInst;
    private bool IsStart; //Start game or no
    private int currentPos; //pos of array vectors

    void Start()
    {
        currentPos = 0;
        placesToInst = new Vector3[6]; //6 cards
        deck = GetComponent<DeckManager>();
        IsStart = true;
        NewHandCards(); //Start game with player's hand
    }

    public void NewHandCards()
    {
        
        int x = -200, y = -350;
        for (int i = 0; i < 6; i++)
        {
            if (IsStart)
            {
                handCards[i].GetComponent<Card>().cardStat = deck.GetCard();
                handCards[i].GetComponent<CardVisual>().SetVisual();
                //GameObject card = Instantiate(deck.GetCard(), new Vector3(x, y, 0), Quaternion.identity) as GameObject;
                //card.transform.SetParent(GameObject.FindGameObjectWithTag("CanvasCard").transform, false);

            }
            else
            {
                if (!handCards[i].GetComponentInChildren<Canvas>().enabled)
                {
                    handCards[i].GetComponent<Card>().cardStat = deck.GetCard();
                    handCards[i].GetComponentInChildren<Canvas>().enabled = true;
                    //GameObject card = Instantiate(deck.GetCard(), placesToInst[i], Quaternion.identity) as GameObject; //Place cards to void places
                    //card.transform.SetParent(GameObject.FindGameObjectWithTag("CanvasCard").transform, false);
                }
            }

            x += 180;
        }
        if(!IsStart)
            for (int i = 0; i < placesToInst.Length; i++)
                placesToInst[i] = new Vector3(0, 0, 0);
        IsStart = false;
        currentPos = 0;
    }

    public void AdPlaceToInst(Vector3 place)
    {
        placesToInst[currentPos] = place;
        currentPos++;
    }
}
