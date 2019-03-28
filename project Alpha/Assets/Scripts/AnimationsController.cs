//Script about animations of chatacters

using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    Animator characterAnimator; //current chatacter's animator

    public bool IsPlayer;

    void Start()
    {
        characterAnimator = GetComponent<Animator>();
    }

    public void MakeDamageAnim()
    {
        if (IsPlayer)
        {
            GetComponent<Animator>().Play("Demo2"); //Punch
        } else 
        GetComponent<Animator>().Play("Armature|Kharatov_Ex1"); //Punch
    }


    public void MakeHealAnim()
    {
        if (IsPlayer)
        {
            GetComponent<Animator>().Play("Demo1"); //Punch
        }
        else
            GetComponent<Animator>().Play("Armature|Kharatov_Ex2"); //Heal
    }



}
