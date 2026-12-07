using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class WalkingPerson : MonoBehaviour
{
    [SerializeField]
    private GameObject shoe1;
    [SerializeField]
    private GameObject shoe2;
    [SerializeField]
    private float legSpeed;
    [SerializeField]
    private float shadowDuration;
    [SerializeField]
    private float loweringAndRaisingDuration;
    [SerializeField]
    private float waitingDuration;
    private int maxStepsToDestroy = 2;
    [SerializeField]
    private float startWalkingDelay = 2f;

    private bool shoe1Moving;
    private bool firstStep;

    private WalkingShoe shoe1Script;
    private WalkingShoe shoe2Script;
    private float totalForwardTimeInOneStep;

    public void SetMaxStepsToDestroy(int steps)
    {
        maxStepsToDestroy = steps;
    }
    private void Awake()
    {
        shoe1Script = shoe1.GetComponent<WalkingShoe>();
        shoe2Script = shoe2.GetComponent<WalkingShoe>();
    }

    void Start()
    {
        shoe1Moving = true;
        firstStep = true;
        totalForwardTimeInOneStep = waitingDuration + 2*shadowDuration;
        StartCoroutine(WaitToStartWalking());
    }
    private IEnumerator WaitToStartWalking()
    {
        SetInitialStatesAndValues();
        yield return new WaitForSeconds(startWalkingDelay);
        shoe1Script.IncreaseLegSpeed();
        shoe1Script.Show();
        shoe1Script.StartWalking();
        shoe1Script.SetShadowFormingState();
    }
    private void SetInitialStatesAndValues()
    {
        shoe1Script.SetWalkingParamaters(legSpeed, shadowDuration, loweringAndRaisingDuration, waitingDuration, maxStepsToDestroy);
        shoe2Script.SetWalkingParamaters(legSpeed, shadowDuration, loweringAndRaisingDuration, waitingDuration, maxStepsToDestroy);
        shoe1Script.StopWalking();
        shoe2Script.StopWalking();
        shoe1Script.Hide();
        shoe2Script.Hide();

    }
    private void Update()
    {
       if(shoe1 != null && shoe2 != null)
       {
            if (shoe1Script.CurState == WalkingShoe.ShoeStates.Stomping && shoe1Moving)
            {
                shoe1Moving = false;
                if(firstStep)
                {
                    StartCoroutine(TriggerFirstStep());
                    shoe1Script.NormalizeLegSpeed();
                }
                else
                {
                    shoe2Script.SetRaisingState();
                }
            }
            else if (shoe2Script.CurState == WalkingShoe.ShoeStates.Stomping && !shoe1Moving)
            {
                shoe1Moving = true;
                shoe1Script.SetRaisingState();
                
            }

       }
       else if (shoe1Moving)
       {
            StartCoroutine(TriggerLastStep());
       }
       
    }

    private IEnumerator TriggerLastStep()
    {
        shoe1Moving = false;
        yield return new WaitForSeconds(totalForwardTimeInOneStep);
        shoe2Script.SetRaisingState();
        yield return new WaitForSeconds(totalForwardTimeInOneStep);
        Destroy(this.gameObject);

    }
    private IEnumerator TriggerFirstStep()
    {
        firstStep = false;
        yield return new WaitForSeconds(totalForwardTimeInOneStep);
        shoe2Script.Show();
        shoe2Script.StartWalking();
        shoe2Script.SetShadowFormingState();
    }
}
