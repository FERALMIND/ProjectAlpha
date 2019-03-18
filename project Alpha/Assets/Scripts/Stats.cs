using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stats : MonoBehaviour
{

    public string name_pers;
    public float hp; // maximum Health
    public float curHP; // current Health
    public float damage;
    public float protect;
    public float freezeStatus;
    public float mp;  // maximum mp
    public float curMP;// current mp
    public Image HP;
    public Image MP;


    private void Start()
    {
        freezeStatus = 0; 
        HP.fillAmount = curHP / hp;
        MP.fillAmount = curMP / mp;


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
        HP.fillAmount = curHP / hp;
    }
    public void CousDamage(float dam) // change amount of health after causing damage
    {
        damage = dam - protect;
        curHP -= damage;
        protect = 0;
        HP.fillAmount = curHP / hp;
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
        MP.fillAmount = curMP / mp;
    }
    public void UseMP(float price)  // use mp to buy card
    {
        curMP -= price;
        MP.fillAmount = curMP / mp;
    }
    public void ChangeMP(float price)  //change MP in HPBar after move
    {
        MP.fillAmount = curMP / mp;
    }

    public void PlusFreeze(int freeze)
    {
        freezeStatus += freeze;
    }

    public bool IsFreeze()
    {
        return freezeStatus >= 10;
    }

    public void SetStartFreeze()
    {
        freezeStatus = 0;
    }
}

