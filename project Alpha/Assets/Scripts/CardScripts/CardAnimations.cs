using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Collections;
using UnityEngine.UI;

public class CardAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //For animations
    private float startScale;
    private float startPosY;
    private Vector3 startRotVec;
    private Vector3 rotateVec;
    public float step;
    public GameObject[] cardImage;
    public GameObject canvasTips;
    private bool mouseOnCard;

    private void Start()
    {
        mouseOnCard = false;
        startScale = transform.localScale.x;
        startPosY = transform.localPosition.y;
        startRotVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z);
        rotateVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOnCard = true;
        if (transform.localPosition.y == startPosY)
        {
            //For start rotation
            startRotVec = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, transform.eulerAngles.z);
           
            //Animations
            
            gameObject.transform.DOScale(startScale + 1f, 0.2f);
            gameObject.transform.DOLocalMoveY(startPosY + 200f, 0.2f);
            gameObject.transform.DORotate(rotateVec, 0.2f);
            gameObject.transform.SetSiblingIndex(GetComponent<CardVisual>().numberOfCards);
            StartCoroutine(CardAppearance());
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOnCard = false;
        //Animations to start positions
        gameObject.transform.DOScale(startScale, 0.2f);
        gameObject.transform.DOLocalMoveY(startPosY, 0.2f);
        gameObject.transform.DORotate(startRotVec, 0.2f);
        gameObject.transform.SetSiblingIndex(GetComponent<CardVisual>().cardNum+1);
        CanvasDisappear();
    }

    private IEnumerator CardAppearance()
    {
        yield return new WaitForSeconds(5);
        if (mouseOnCard)
        {
            canvasTips.SetActive(true);
            foreach (GameObject cI in cardImage)
            {
                cI.GetComponent<Image>().canvasRenderer.SetAlpha(0f);
                cI.GetComponentInChildren<Text>().canvasRenderer.SetAlpha(0f);
                if (cI.tag != "NotShow")
                {
                    cI.GetComponent<Image>().CrossFadeAlpha(1f, 3f, true);
                    cI.GetComponentInChildren<Text>().CrossFadeAlpha(1f, 3f, true);
                }
            }
        }


    }

    private void CanvasDisappear()
    {
        canvasTips.SetActive(false);
    }
      

}
