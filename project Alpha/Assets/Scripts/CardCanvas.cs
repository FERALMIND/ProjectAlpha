using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CardCanvas : MonoBehaviour
{
    public GameObject canvas;

    private DeckManager deck;


    void Start()
    {
        deck = GetComponent<DeckManager>();
        NewHandCards();
    }

    public void NewHandCards()
    {
        int x = -700, y = -350;
        for (int i = 0; i < 6; i++)
        {
            GameObject card = Instantiate(deck.GetCard(), new Vector3(x, y, 0), Quaternion.identity) as GameObject;
            card.transform.SetParent(GameObject.FindGameObjectWithTag("CanvasCard").transform, false);
            x += 180;
        }
    }

    public void PutLastCards(GameObject card)
    {
        deck.PutCard(card);
    }

}
