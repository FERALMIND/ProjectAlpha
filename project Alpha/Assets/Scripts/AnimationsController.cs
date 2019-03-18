//Script about animations of chatacters

using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    Animator characterAnimator; //current chatacter's animator

    void Start()
    {
        characterAnimator = GetComponent<Animator>();
    }

    public void MakeDamageAnim()
    {
        GetComponent<Animator>().Play("Armature|Kharatov_Ex1"); //Punch
    }


    public void MakeHealAnim()
    {
        GetComponent<Animator>().Play("Armature|Kharatov_Ex2"); //Heal
    }



}
