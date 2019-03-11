using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stats : MonoBehaviour
{

    public string name_pers;
    public float hp;
    public float curHP;
    public float demage;
    public float protect;
    public float mp;
    public float curMP;
    public Image HP;
    public Image MP;


    private void Start()
    {
        HP.fillAmount = curHP / hp;
        MP.fillAmount = curMP / mp;


    }
    public void UseProtect(float protect)
    {
        this.protect += protect;
    }
    public void CousDemage(float dem)
    {
        demage = dem - protect;
        curHP -= demage;
        protect = 0;
        HP.fillAmount = curHP / hp;
    }
    public void UseMP(float price)
    {
        curMP -= price;
        MP.fillAmount = curMP / mp;
    }
}

