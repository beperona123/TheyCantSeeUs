using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class MasterAntMovement : MonoBehaviour
{

    [SerializeField] private float _forwardSpeed;
    [SerializeField] private float _backwardSpeed;
    private float _initialForwardSpeed;
    private float _initialBackwardSpeed;
    [SerializeField] [Range(1.0f, 5.0f)] private float _rotationSpeed;
    public Vector3 CurVelocity { get; private set; }
    private Rigidbody2D _rBody;

    public void Awake()
    {
        _rBody = GetComponent<Rigidbody2D>();
        _initialForwardSpeed = _forwardSpeed;
        _initialBackwardSpeed = _backwardSpeed;
    }
    public void MoveBackward(Vector3 movInput)
    {
        Vector3 nextPos = CalculateNextPosition(movInput, _backwardSpeed);
        _rBody.MovePosition(nextPos);
    }
    public void MoveForward(Vector3 movInput)
    {
        Vector3 nextPos = CalculateNextPosition(movInput, _forwardSpeed);
        _rBody.MovePosition(nextPos);
    }
    public void PointToMouse(Vector3 mouseScreenPos)
    {
        Vector3 worldMousePos = GetWorldPosWithZed0(mouseScreenPos);
        float antToMouseAngle = GetAngleToPoint(worldMousePos, this.transform.position);
        Quaternion antToMouseQuat = GetQuaternionWithAngleInZed(antToMouseAngle);
        transform.rotation = Quaternion.Slerp(transform.rotation, antToMouseQuat, Time.fixedDeltaTime * _rotationSpeed);
    }
    private Vector3 CalculateNextPosition(Vector3 movInput, float speed)
    {
        CurVelocity = movInput * speed * Time.fixedDeltaTime;
        Vector3 nextPos = this.transform.position + CurVelocity;
        return nextPos;
    }
    private Quaternion GetQuaternionWithAngleInZed(float angle)
    {
        Vector3 rotationInZed = new Vector3(0, 0, angle - 90);
        Quaternion quaternionInZed = Quaternion.Euler(rotationInZed);
        return quaternionInZed;
    }

    private Vector3 GetWorldPosWithZed0(Vector3 pos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(pos);
        worldPos = new Vector3(worldPos.x, worldPos.y, 0);
        return worldPos;
    }

    private float GetAngleToPoint(Vector3 target, Vector3 pointer)
    {
        Vector3 dir = target - pointer;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        return angle;
    }

    public void DecreaseSpeed(float factor = 2)
    {
        _forwardSpeed /= factor;
        _backwardSpeed /= factor;
    }

    public void NormalizeSpeed()
    {
        _forwardSpeed = _initialForwardSpeed;
        _backwardSpeed = _initialBackwardSpeed ;  
    }
    public void IncreaseSpeed(float factor = 2)
    {
        _forwardSpeed *= factor;
        _backwardSpeed *= factor;
    }
}
