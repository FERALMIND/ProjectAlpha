using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CardCanvas : MonoBehaviour
{
    public GameObject c;
    public GameObject canvas;
    // Start is called before the first frame update
    void Start()
    {
        int x = -700, y = -250;
        for (int i = 0; i < 6; i++)
        {
             fakeRandom(Random.Range(1, 501));
            GameObject enemy = Instantiate(c, new Vector3(x, y, 0), Quaternion.identity) as GameObject;
            enemy.transform.SetParent(GameObject.FindGameObjectWithTag("CanvasCard").transform, false);
            x += 180;
  
        }

    }
    public void fakeRandom(int r)
    {
        if (r%2==0)
        {
            
            c.GetComponent<Card>().damage = 5;
            c.GetComponent<Card>().protection = 0;
            c.GetComponent<Card>().cost = 3;
           
            
        }
        if (r % 2 != 0)
        {
            c.GetComponent<Card>().damage = 2;
            c.GetComponent<Card>().protection = 2;
            c.GetComponent<Card>().cost = 3;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
