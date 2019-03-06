using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card : MonoBehaviour
{
    // Start is called before the first frame update
    public int damege, protection, cost;
    public string type;
    public Card(string t)
    {
        if (type == "attack")
        {
            damege = 3;
            cost = 1;
            protection = 0;
        }
        if (type == "protect")
        {
            damege = 0;
            cost = 1;
            protection = 2;
        }
    }
    public void CardClick()
    {
        if (type == "protect")
        {
            //передаем значения
        }
        if (type == "attack")
        {
            //передаем значения 
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
