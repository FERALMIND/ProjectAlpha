using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Card : MonoBehaviour
{
    // Start is called before the first frame update
    public int damage, protection, cost;
    public string type;

    public void CardClick()
    {
        
        GameObject but = GameObject.Find("MyObject");
        MoveButton button = but.GetComponent<MoveButton>();
        button.sumDamage+=damage;
        button.sumProtection += protection;

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
