using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Card : MonoBehaviour
{
    // Start is called before the first frame update
    public int damage, protection, cost;
    public string type;
    //public MoveButton button;

    public void CardClick()
    {


        GameObject b = GameObject.FindGameObjectWithTag("MoveButTag");
        b.GetComponent<MoveButton>().sumDamage += damage;
        b.GetComponent<MoveButton>().sumProtection += protection;
      

    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
