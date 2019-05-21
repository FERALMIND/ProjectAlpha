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
        characterAnimator.Play("Default Take"); //Punch
    }

    public void MakeRangeAnim()
    {
        characterAnimator.Play("WizardAttack");
    }


    public void MakeHealAnim()
    {
        characterAnimator.Play("WizardCall"); //Punch

    }

    public void BoxOpenAnim()
    {
        characterAnimator.Play("Armature|BoxOpen");
    }

    public void BoxCloseAnim()
    {
        characterAnimator.Play("Armature|BoxClose ");
    }

}
