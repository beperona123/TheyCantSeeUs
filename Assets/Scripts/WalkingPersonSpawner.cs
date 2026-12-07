using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkingPersonSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject walkingPersonToSpawn;

    [SerializeField]
    private bool randomDelay;
    private bool startedSpawn;
    private float minRandomDelay;
    private float maxRandomDelay;
    [SerializeField]
    private float delay;
    [SerializeField]
    private int maxStepsToDestroy;
    void Start()
    {
        minRandomDelay = delay * 0.5f;
        maxRandomDelay = delay * 2f;
    }

    void Update()
    {
        if(transform.childCount == 0 && !startedSpawn)
        {
            StartCoroutine(SpawnWalkingPerson());
        }
    }

    private IEnumerator SpawnWalkingPerson()
    {
        startedSpawn = true;
        if(randomDelay)
        {
            yield return new WaitForSeconds(Random.Range(minRandomDelay, maxRandomDelay));
        }
        else
        {
            yield return new WaitForSeconds(delay);
        }
      
        var person = Instantiate(walkingPersonToSpawn, transform);
        person.GetComponent<WalkingPerson>().SetMaxStepsToDestroy(maxStepsToDestroy);
        startedSpawn = false;
        person.transform.rotation = transform.rotation;
    }
}
