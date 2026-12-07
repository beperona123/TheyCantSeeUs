using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasterAntInput : MonoBehaviour
{
    public Vector3 MovInput { get; private set; }
    public Vector3 MouseScreenPos { get; private set; }
    void Update()
    {
        MovInput = new Vector3(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"),0);
        MouseScreenPos = Input.mousePosition;
    }
}
