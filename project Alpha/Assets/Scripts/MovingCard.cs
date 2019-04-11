using UnityEngine;

public class MovingCard : MonoBehaviour
{
    public Stats player;
    public Stats enemy;

    public Canvas visualCard;
    public Card card; //Current card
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
        dragging = true;
    }

    //Use card on mouseBtnUp
    public void PushCard()
    {
        if (dragging)
        {
            dragging = false;
            visualCard.enabled = false;
            card.UseCard(player, enemy);
        }
    }
    
}
