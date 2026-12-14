using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Spawns a WalkingPerson prefab whenever the previous pedestrian finishes crossing.
    /// </summary>
    public class WalkingPersonSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject walkingPersonToSpawn;
        [SerializeField] private bool randomDelay;
        [SerializeField] private float delay;
        [SerializeField] private int maxStepsToDestroy;

        private WaitForSeconds fixedDelayWait;
        private float minRandomDelay;
        private float maxRandomDelay;
        private bool startedSpawn;

        private void Start()
        {
            minRandomDelay = delay * 0.5f;
            maxRandomDelay = delay * 2f;
            fixedDelayWait = new WaitForSeconds(delay);
        }

        private void Update()
        {
            if (transform.childCount == 0 && !startedSpawn && walkingPersonToSpawn != null)
            {
                StartCoroutine(SpawnWalkingPerson());
            }
        }

        private IEnumerator SpawnWalkingPerson()
        {
            startedSpawn = true;

            if (randomDelay)
            {
                yield return new WaitForSeconds(Random.Range(minRandomDelay, maxRandomDelay));
            }
            else
            {
                yield return fixedDelayWait;
            }

            GameObject person = Instantiate(walkingPersonToSpawn, transform);
            if (person.TryGetComponent<WalkingPerson>(out var walkingPerson))
            {
                walkingPerson.SetMaxStepsToDestroy(maxStepsToDestroy);
            }

            person.transform.rotation = transform.rotation;
            startedSpawn = false;
        }
    }
}
