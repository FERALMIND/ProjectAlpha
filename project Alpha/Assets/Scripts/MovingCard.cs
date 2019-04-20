using UnityEngine;

public class MovingCard : MonoBehaviour
{
    public Stats player;
    public Stats enemy;
    public Canvas visualCanvasCard;
    public Card card; //Current card
    public CardVisual cardVisual; //Current card
    private bool dragging = false; //Dragging object or not 

    private void Update()
    {
        MoveObject();
    }

    public void MoveObject()
    {
        if(dragging)
            transform.position = Input.mousePosition;
    }

    //Dragging card on mouseBtnDown
    public void DraggCard()
    {
        if (player.curMP >= card.cardStat.cost && (card.cardStat.cardClass.ToString() == "A"))
        {
            dragging = true;
        }

    }

    public void ChooseCard()
    {
        if (player.curMP >= card.cardStat.cost && (card.cardStat.cardClass.ToString() != "A"))
        {
            cardVisual.SetCardToSelected();
        }
    }

    //Use card on mouseBtnUp
    public void PushCard()
    {
        if (dragging)
        {
            dragging = false;
            visualCanvasCard.enabled = false; //Card will be invisible
            card.UseCard(player, enemy); //Using card by player into enemy
        }
    }
    
}
