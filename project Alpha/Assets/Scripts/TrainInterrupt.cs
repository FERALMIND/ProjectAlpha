using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainInterrupt : MonoBehaviour
{
    public bool checkContinue= false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TrainingLaunch()
    {
        checkContinue = true;
        Interrupt();
    }
    public void TrainingInterrupt()
    {
        checkContinue = false;
        Interrupt();
    }
    IEnumerator Interrupt()
    {
        
        while (checkContinue) { }
        yield return null;
    }
}
