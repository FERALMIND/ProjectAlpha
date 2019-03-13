using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourEnemy : MonoBehaviour
{
    public int firstcard;
    public int secondcard;
    public int thirdcard;


    public void MoveEnemy(float mp,float price1, float price2, float price3, float price4, float price5, float price6) {
   
       
        float[] prices = { price1, price2, price3, price4, price5, price6 };
        float cost;
        do
        {
            firstcard = Random.Range(0,6);
            secondcard = Random.Range(0,6);
            thirdcard = Random.Range(0,6);
            cost = prices[firstcard] - prices[secondcard] - prices[thirdcard];
        } while (secondcard == firstcard || secondcard == thirdcard || thirdcard == firstcard || mp - cost <= 0);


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
