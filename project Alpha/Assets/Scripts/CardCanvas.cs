//Script about Canvas with all cards in the hand

using UnityEngine;

public class CardCanvas : MonoBehaviour
{

    private DeckManager deck;

    void Start()
    {
        deck = GetComponent<DeckManager>();
        NewHandCards(); //Start game with player's hand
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
}
