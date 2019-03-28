using UnityEngine;
using UnityEngine.UI;

public class Stats : MonoBehaviour
{

    public string namePers; //Name of the Character
    public float hp; // maximum Health
    public float curHP; // current Health
    public float damage;
    public float protect;
    public float freezeStatus;
    public float mp;  // maximum mp
    public float curMP; // current mp
    public Image hpImg;
    public Image mpImg;
    public bool invulnerability = false;


    private void Start()
    {
        freezeStatus = 0;
        hpImg.fillAmount = curHP / hp;
        mpImg.fillAmount = curMP / mp;
    }

    public void UseProtect(float protect) // change amount of health after use protect
    {
        if (curHP == hp) { }
        else if (curHP + protect <= hp)
        {
            curHP += protect;

        }
        else if (curHP + protect > hp)
        {
            curHP = hp;
        }
        hpImg.fillAmount = curHP / hp;
    }

    public void CousDamage(float dam) // change amount of health after causing damage
    {
        if (invulnerability)
        {
            invulnerability = false;
        }
        else
        {
            damage = dam - protect;
            curHP -= damage;
            protect = 0;
            hpImg.fillAmount = curHP / hp;
        }
    }

    public void RecoveryMP(float n_mp)  // increase mp 
    {
        if (curMP == mp) { }
        else if (curMP + n_mp <= mp)
        {
            curMP += n_mp;

        }
        else if (curMP + n_mp > mp)
        {
            curMP = mp;
        }
        mpImg.fillAmount = curMP / mp;
    }

    public void UseMP(float price)  // use mp to buy card
    {
        curMP -= price;
        mpImg.fillAmount = curMP / mp;
    }

    public void ChangeMP(float price)  //change MP in HPBar after move
    {
        mpImg.fillAmount = curMP / mp;
    }

    public void PlusFreeze(int freeze)
    {
        freezeStatus += freeze;
    }

    public bool IsFreeze()
    {
        return freezeStatus >= 10;
    }

    //After pass step freeze to 0
    public void SetStartFreeze()
    {
        freezeStatus = 0;
    }

    //After step plus mana
    public void PluStepMana()
    {
        if (curMP <= mp + 5)
        {
            curMP += 5;
        } else
        {
            curMP = 10;
        }
        mpImg.fillAmount = curMP / mp;
    }
}

