using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdvicePanel : MonoBehaviour
{
    public int n = 5;
    public string[] adviceArray;
    public GameObject adviceText;

    void Start()
    {
        adviceArray= new string[n];
        adviceArray[0] = "0";
        adviceArray[1] = "1";
        adviceArray[2] = "2";
        adviceArray[3] = "3";
        adviceArray[4] = "4";
        //int random = Random.Range(0, n-1);
        AdvicePrint(Random.Range(0, n - 1));

    }
    public void AdvicePrint(int num)
    {
        adviceText.GetComponent<Text>().text = adviceArray[num];
    }

    public void AdviceOnclick()
    {
        AdvicePrint(Random.Range(0, n - 1));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
