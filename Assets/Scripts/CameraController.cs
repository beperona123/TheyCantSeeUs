using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Transform antTrans;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.position = new Vector3(antTrans.position.x, antTrans.position.y,-10 );
    }
}
