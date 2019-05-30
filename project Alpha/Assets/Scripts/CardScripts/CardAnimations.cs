using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class CardAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //For animations
    private float startScale;
    private float startPosY;
    private Vector3 startRotVec;
    private Vector3 rotateVec;

    private void Start()
    {
        startScale = transform.localScale.x;
        startPosY = transform.localPosition.y;
        startRotVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z);
        rotateVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (transform.localPosition.y == startPosY)
        {
            //For start rotation
            startRotVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z);

            //Animations
            gameObject.transform.DOScale(startScale + 1f, 0.2f);
            gameObject.transform.DOLocalMoveY(startPosY + 200f, 0.2f);
            gameObject.transform.DORotate(rotateVec, 0.2f);
            gameObject.transform.SetSiblingIndex(GetComponent<CardVisual>().numberOfCards);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Animations to start positions
        gameObject.transform.DOScale(startScale, 0.2f);
        gameObject.transform.DOLocalMoveY(startPosY, 0.2f);
        gameObject.transform.DORotate(startRotVec, 0.2f);
        gameObject.transform.SetSiblingIndex(GetComponent<CardVisual>().cardNum+1);
    }

}
