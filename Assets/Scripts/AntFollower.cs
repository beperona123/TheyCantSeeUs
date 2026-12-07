using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntFollower : MonoBehaviour
{
    private Ant antScript;
    private Animator animator;
    private Animator masterAntAnim;
    void Start()
    {
        antScript = transform.parent.GetComponent<Ant>();
        animator = GetComponent<Animator>();
        masterAntAnim = transform.parent.GetComponent<Animator>();
    }

    private void Update()
    {
        if(masterAntAnim.GetCurrentAnimatorStateInfo(0).IsName("formiga_Empurrando"))
        {
            animator.SetBool("pushing",true);
        }
        else if(masterAntAnim.GetCurrentAnimatorStateInfo(0).IsName("formiga_Idle"))
        {
            animator.SetBool("pushing", false);
            animator.SetBool("walking", false);
        }
        else if (masterAntAnim.GetCurrentAnimatorStateInfo(0).IsName("formiga_Walk"))
        {
            animator.SetBool("pushing", false);
            animator.SetBool("walking", true);
        }
    }


}
