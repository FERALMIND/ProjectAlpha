using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card")]
public class CardStats : ScriptableObject
{
    //Enum for class (ability, equipment) of card
    public enum CardClass
    {
       Spell, //Spell
       Item, //Item
       Consumable //Consumable
    };

    //Type of card (freezing,)
    public enum CardType
    {
        Freezing,
        B
    };

    //Rare of card
    public enum CardRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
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
    public CardType cardType;
    public CardClass cardClass;
    public CardRarity cardRarity;
    public bool IsAttack;

    public bool IsUntilCourse;

}
