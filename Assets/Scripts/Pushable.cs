using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pushable : MonoBehaviour
{
    [SerializeField]
    private int antsToPush;

    private Rigidbody2D rBody;
    private Collider2D col;

    void Start()
    {

        rBody = GetComponent<Rigidbody2D>();
        rBody.isKinematic = true;
        rBody.useFullKinematicContacts = true;
        col = GetComponent<Collider2D>();
    }
    public bool CanAntsPush(int numberOfAnts)
    {
        if (numberOfAnts >= antsToPush)
        {
            rBody.isKinematic = false;
            return true;
           
        }
        else
        {
            return false;
        }

    }

    public void Stop()
    {
        rBody.velocity = Vector2.zero;
        rBody.angularVelocity = 0;
        rBody.isKinematic = true;
        rBody.useFullKinematicContacts = true;
    }
}
