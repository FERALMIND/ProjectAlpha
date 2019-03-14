using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{

    public int damage, heal, cost, freezing;
    public string nameC = "";

    private GameObject player;

    private GameManager gameManager;

    void Start()
    {
        player = GameObject.Find("kharatovPlayer");
        gameManager = FindObjectOfType<GameManager>();
        GetComponentInChildren<Text>().text = nameC + "\nDmg: " + damage + "\nHeal: " + heal + "\nCst: " + cost + "\nFrz: " + freezing;
    }

    public void CardClick()
    {
        if (gameManager.GetCurrentNumOfCards() < 6 && player.GetComponent<Stats>().curMP >= cost) //Only 6 cards for step
        {
            if (name == "frost bolt" || name == "ice lance" || name == "flurry")
                player.GetComponent<AnimationsController>().MakeDamageAnim();
            else player.GetComponent<AnimationsController>().MakeHealAnim();

            GameObject b = GameObject.FindGameObjectWithTag("MoveButTag");
            b.GetComponent<MoveButton>().sumDamage += damage;
            b.GetComponent<MoveButton>().sumHeal += heal;
            b.GetComponent<MoveButton>().sumCost += cost;
            b.GetComponent<MoveButton>().sumFreeze += freezing;
            gameManager.PlusCard();

            //Set card to not active
            GetComponent<Image>().enabled = false;
            GetComponent<Button>().interactable = false;
            GetComponentInChildren<Text>().enabled = false;

            FindObjectOfType<GameManager>().AddVecEmptyCards(GetComponent<Transform>().localPosition);

            

            Destroy(gameObject);
        } else
        {
            gameManager.SetNullCards();
        }

    }


    public void SetActive()
    {
        GetComponent<Image>().enabled = true;
        GetComponent<Button>().interactable = true;
        GetComponentInChildren<Text>().enabled = true;
    }
}
