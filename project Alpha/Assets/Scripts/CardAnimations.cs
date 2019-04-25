using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class CardAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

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

}
