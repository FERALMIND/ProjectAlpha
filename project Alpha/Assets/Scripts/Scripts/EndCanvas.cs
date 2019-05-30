using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class EndCanvas : MonoBehaviour
{
    public GameObject endCanvas;
    public GameObject endText;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void ifEndGame(float hp, string name)
    {
        if (hp < 0)
        {
            
             endCanvas.SetActive(true);
            if (name.Equals("enemy"))
            {
                endText.GetComponent<Text>().text = "Вы победили";
                AudioControl.PlaySound("WinSound");
            }
                
            else
            {
                endText.GetComponent<Text>().text = "Вы проиграли";
                AudioControl.PlaySound("LoseSound");
            }
                
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
