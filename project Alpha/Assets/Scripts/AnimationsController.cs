using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    Animator characterAnimator;

    void Start()
    {
        characterAnimator = GetComponent<Animator>();
    }

    public void MakeDamageAnim()
    {
        GetComponent<Animator>().Play("Armature|Kharatov_Ex1");
    }


    public void MakeHealAnim()
    {
        GetComponent<Animator>().Play("Armature|Kharatov_Ex2");
    }



}
