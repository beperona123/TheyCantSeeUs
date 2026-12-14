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
        rBody.bodyType = RigidbodyType2D.Kinematic;
        rBody.useFullKinematicContacts = true;
        col = GetComponent<Collider2D>();
    }
    public bool CanAntsPush(int numberOfAnts)
    {
        if (numberOfAnts >= antsToPush)
        {
            rBody.bodyType = RigidbodyType2D.Dynamic;
            return true;
           
        }
        else
        {
            return false;
        }

    }

    public void Stop()
    {
        rBody.linearVelocity = Vector2.zero;
        rBody.angularVelocity = 0;
        rBody.bodyType = RigidbodyType2D.Kinematic;
        rBody.useFullKinematicContacts = true;
    }
}
