//Script about card attributes and interaction

using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int damage, heal, cost, freezing, cooldown; //Stats of card
    public string nameC = ""; //Name of card
    public bool IsAttack;

    private GameObject player;
    private MoveButton moveBtn;
    private GameManager gameManager;

    void Start()
    {
        player = GameObject.Find("kharatovPlayer");
        moveBtn = FindObjectOfType<MoveButton>();
        gameManager = FindObjectOfType<GameManager>();
        // Set stats text on card
        GetComponentInChildren<Text>().text = nameC + "\nDmg: " + damage + "\nHeal: " + heal + 
            "\nCst: " + cost + "\nFrz: " + freezing;
    }

    public void CardClick()
    {

        if (IsEnoughMana())
        {
            //Animations
            if (IsAttack) //If card for attack => attack anim 
                player.GetComponent<AnimationsController>().MakeDamageAnim();
            else player.GetComponent<AnimationsController>().MakeHealAnim();

            //Set plus to sumStats
            moveBtn.sumDamage += damage;
            moveBtn.sumHeal += heal;
            moveBtn.sumCost += cost;
            moveBtn.sumFreeze += freezing;

            //Set card to not active
            GetComponent<Image>().enabled = false;
            GetComponent<Button>().interactable = false;
            GetComponentInChildren<Text>().enabled = false;

            Destroy(gameObject); //Destroy card for optimization
        }

    }

    public void SetActive()
    {
        GetComponent<Image>().enabled = true;
        GetComponent<Button>().interactable = true;
        GetComponentInChildren<Text>().enabled = true;
    }

    private bool IsEnoughMana()
    {
        return (moveBtn.sumCost + cost <= player.GetComponent<Stats>().curMP);
    }
}
