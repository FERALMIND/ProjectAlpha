using UnityEngine;

public class MovingCard : MonoBehaviour
{
    public Stats player;
    public Stats enemy;
    public Canvas visualCanvasCard;
    public Card card; //Current card
    public CardVisual cardVisual; //Current card
    public GameObject cardTarget;
    public GameObject cardPanel;
    private bool dragging = false; //Dragging object or not 
    private bool target = false; //Dragging object or not 

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>();
        enemy = GameObject.FindGameObjectWithTag("enemy").GetComponent<Stats>();
    }

    private void Update()
    {
        MoveObject();
    }

    public void MoveObject()
    {
        if (dragging)
        {
            transform.position = Input.mousePosition;
        }
        if(dragging && transform.position.y > 500 && card.cardStat.cardClass.ToString() != "A")
        {
            cardPanel.SetActive(false);
            cardTarget.SetActive(true);
            target = true;
        } 
    }

    //Dragging card on mouseBtnDown
    public void DraggCard()
    {
        if (player.curMP >= card.cardStat.cost)
        {
            dragging = true;
        }
    }

    //Use card on mouseBtnUp
    public void PushCard()
    {
        if (dragging)
        {
            AudioControl.PlaySound("DealCardSound");
            dragging = false;
            visualCanvasCard.enabled = false; //Card will be invisible
            cardPanel.SetActive(true);
            cardTarget.SetActive(false);
            card.UseCard(player, enemy); //Using card by player into enemy
        }
    }
    
}
