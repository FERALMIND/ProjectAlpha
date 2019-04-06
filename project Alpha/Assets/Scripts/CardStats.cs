using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card")]
public class CardStats : ScriptableObject
{
    //Enum for type of card
    public enum CardTypes
    {
       A,
       B
    };

    public Mesh cardModel; //Model of card

    [TextArea(2,4)]
    public string discription;

    [Header("Stats")]
    public int damage;
    public int heal;
    public int cost;
    public int freezing;
    public int cooldown;
    public CardTypes typeCard;
    public int coolDownStat;


}
