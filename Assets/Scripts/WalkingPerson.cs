using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Coordinates alternating left/right shoe steps for a walking pedestrian hazard.
    /// </summary>
    public class WalkingPerson : MonoBehaviour
    {
        [SerializeField] private GameObject shoe1;
        [SerializeField] private GameObject shoe2;
        [SerializeField] private float legSpeed;
        [SerializeField] private float shadowDuration;
        [SerializeField] private float loweringAndRaisingDuration;
        [SerializeField] private float waitingDuration;
        [SerializeField] private float startWalkingDelay = 2f;

        private WalkingShoe shoe1Script;
        private WalkingShoe shoe2Script;
        private WaitForSeconds startDelayWait;
        private WaitForSeconds singleStepWait;
        private int maxStepsToDestroy = 2;
        private bool shoe1Moving;
        private bool firstStep;

        public void SetMaxStepsToDestroy(int steps) => maxStepsToDestroy = steps;

        private void Awake()
        {
            if (shoe1 != null)
            {
                shoe1Script = shoe1.GetComponent<WalkingShoe>();
            }

            if (shoe2 != null)
            {
                shoe2Script = shoe2.GetComponent<WalkingShoe>();
            }
        }

        private void Start()
        {
            shoe1Moving = true;
            firstStep = true;

            float totalForwardTimeInOneStep = waitingDuration + 2f * shadowDuration;
            startDelayWait = new WaitForSeconds(startWalkingDelay);
            singleStepWait = new WaitForSeconds(totalForwardTimeInOneStep);

            StartCoroutine(WaitToStartWalking());
        }

        private IEnumerator WaitToStartWalking()
        {
            InitializeShoes();
            yield return startDelayWait;

            if (shoe1Script != null)
            {
                shoe1Script.IncreaseLegSpeed();
                shoe1Script.Show();
                shoe1Script.StartWalking();
                shoe1Script.SetShadowFormingState();
            }
        }

        private void InitializeShoes()
        {
            ConfigureShoe(shoe1Script);
            ConfigureShoe(shoe2Script);
        }

        private void ConfigureShoe(WalkingShoe shoe)
        {
            if (shoe == null)
            {
                return;
            }

            shoe.SetWalkingParameters(
                legSpeed,
                shadowDuration,
                loweringAndRaisingDuration,
                waitingDuration,
                maxStepsToDestroy);
            shoe.StopWalking();
            shoe.Hide();
        }

        private void Update()
        {
            if (shoe1 != null && shoe2 != null && shoe1Script != null && shoe2Script != null)
            {
                if (shoe1Script.CurState == WalkingShoe.ShoeStates.Stomping && shoe1Moving)
                {
                    shoe1Moving = false;
                    if (firstStep)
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
            yield return singleStepWait;

            if (shoe2Script != null)
            {
                shoe2Script.SetRaisingState();
            }

            yield return singleStepWait;
            Destroy(gameObject);
        }

        private IEnumerator TriggerFirstStep()
        {
            firstStep = false;
            yield return singleStepWait;

            if (shoe2Script != null)
            {
                shoe2Script.Show();
                shoe2Script.StartWalking();
                shoe2Script.SetShadowFormingState();
            }
        }
    }
}
