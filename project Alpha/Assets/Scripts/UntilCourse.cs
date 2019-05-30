using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UntilCourse : MonoBehaviour
{
    bool untilInvulnerability = false;
    //public int untilDemage = 0;
    List<string> UntilEffects = new List<string>();// list of cards name
    public void UntilCAdd( string ef)
    {
        UntilEffects.Add(ef);
        
    }
    public void UntilCEnd(Stats person)
    {
        UntilEffects.Clear();
        person.invulnerability = false;
        person.untilDemage = 0;

    }
    public void UntilCCheck( /*GameObject CheckCard,*/ Stats person, Stats enemy)
    {
        foreach (string temp in UntilEffects)
        {
            if (temp.Equals("Зелье мороза")) //&& CheckCard.GetComponent<Card>().cardStat.cardType== "freezing")
            {
                enemy.CousDamage(2);
                enemy.PlusFreeze(5);
            }

            if (temp.Equals("Раскол")) //&& CheckCard.GetComponent<Card>().cardStat.cardType== "freezing")
            {
                enemy.CousDamage(2);
            }

            if (temp.Equals("Невидимость"))
            {
                person.invulnerability = true;
            }

            if (temp.Equals("Стена льда"))
            {
                person.untilDemage = 2;
            }


        }
    }
    /*public bool UntilDem()//player invulnerable?
    {
        return (untilDemage!=0) ;
    }*/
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
