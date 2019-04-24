using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UntilCourse : MonoBehaviour
{
    bool untilInvulnerability = false;
    int untilDemage = 0;
    List<string> UntilEffects = new List<string>();// list of cards name
    public void UntilCAdd( string ef)
    {
        UntilEffects.Add(ef);
        
    }
    public void UntilCEnd()
    {
        UntilEffects.Clear();
        untilInvulnerability = false;
    }
    public void UntilCCheck( GameObject CheckCard, Stats person)
    {
        foreach (string temp in UntilEffects)
        {
            if (temp.Equals("frost potion")) //&& CheckCard.GetComponent<Card>().cardStat.cardType== "freezing")
            {
                person.CousDamage(2);
                person.PlusFreeze(5);
            }

            if (temp.Equals("shatter")) //&& CheckCard.GetComponent<Card>().cardStat.cardType== "freezing")
            {
                person.CousDamage(2);
            }

            if (temp.Equals("invisibility"))
            {
                untilInvulnerability = true;
            }

            if (temp.Equals("ice barrier"))
            {
                untilDemage = 2;
            }


        }
    }
    public bool UntilInv()//player invulnerable?
    {
        return untilInvulnerability;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
