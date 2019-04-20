using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public CardStats cardStats; //Asset with values of cards

    //public MeshFilter cardModel; //Model of card

    //Objects of card
    public Text nameCard;
    public Text discriptionCard;
    public Text manaCard;
    public Text typeCard;
    public Text coolDownStat;

    public Image backLight;

    public float rotateDegree;
    public float upY;

    //For animations
    private float startScale;
    private float startPosY;


    private void Start()
    {
        startScale = transform.localScale.x;
        startPosY = transform.localPosition.y;
        //Cards like in hands
        //transform.Rotate(0f, 0f, rotateDegree);
        //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + upY, transform.localPosition.z);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        gameObject.transform.DOScale(startScale + 1f, 0.2f);
        gameObject.transform.DOLocalMoveY(startPosY + 200f, 0.2f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        gameObject.transform.DOScale(startScale, 0.2f);
        gameObject.transform.DOLocalMoveY(startPosY, 0.2f);
    }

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

    public void SetCardToSelected()
    {
        backLight.enabled = true;
    }

    public void SetCardToUnabled()
    {
        backLight.enabled = false;
    }

}
