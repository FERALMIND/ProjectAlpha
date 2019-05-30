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
    public int curMP; // current mp
    public Image[] hpImg;
    public Image[] mpImg;
    public Image mpImgField;
    public Text[] hpTxt;
    public Text manaText;
    public bool invulnerability = false;
    public EndCanvas endCanvas;
    public int untilDemage;

    private void Start()
    {
        freezeStatus = 0;
        ChangeManaVisual();
        ChangeHealthVisual();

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
        ChangeHealthVisual();
    }

    public void CousDamage(float dam) // change amount of health after causing damage
    {
        if (invulnerability)
        {
            invulnerability = false;
        }
        else
        {
            if (untilDemage != 0)
            {
                dam = untilDemage;
            }
            damage = dam - protect;
            curHP -= damage;
            protect = 0;
            ChangeManaVisual();
            ChangeHealthVisual();
        }

        endCanvas.ifEndGame(curHP, gameObject.tag);
    }

    public void UseMP(int price)  // use mp to buy card
    {
        curMP -= price;
        ChangeManaVisual();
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
        if (curMP <= mp - 5)
        {
            curMP += 5;
        } else
        {
            curMP = 10;
        }
        ChangeManaVisual();
    }

    public void ChangeManaVisual()
    {
        for(int i = 0; i < curMP; i++)
        {
            mpImg[i].enabled = true;
        }

        for(int i = curMP; i < mpImg.Length; i++)
        {
            mpImg[i].enabled = false;

        }

        manaText.text = curMP.ToString();
        mpImgField.fillAmount = curMP / mp;
    }

    public void ChangeHealthVisual()
    {

        foreach (Image img in hpImg)
            img.fillAmount = curHP / hp;
        foreach (Text txt in hpTxt)
            txt.text = curHP.ToString();

    }

    public void PlusMana(int m)
    {
        if (curMP <= mp - 5)
        {
            curMP += m;
        }
        else
        {
            curMP = 10;
        }
        ChangeManaVisual();
    }
 
}

