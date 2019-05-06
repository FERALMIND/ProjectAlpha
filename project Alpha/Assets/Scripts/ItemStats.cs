using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Item")]
public class ItemStats : ScriptableObject
{

    public Mesh Model; //Model of item

    public enum ItemType
    {
        P,  //Passive item
        A   //Active item
    };

    [TextArea(2, 4)]
    public string description;

    [Header("Stats")]
    public ItemType itemType;

    public int PlayerDamage;
    public int ElemDamage;

    public int PlayerFreezeDamage;
    public int ElemFreezeDamage;

    public int PlayerHeal;
    public int ElemHeal;

    public int PlayerProtect;
    public int ElemProtect;

    public int Cooldown;
    public bool IsActive;

    public bool Destroyed;
}
