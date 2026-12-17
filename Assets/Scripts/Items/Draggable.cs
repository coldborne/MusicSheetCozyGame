using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Draggable : MonoBehaviour
{
    private const float HalfTurn = 180f;
    private const float FullTurn = 360f;

    [SerializeField, Min(0f)] private float _followSharpness = 12f;
    [SerializeField, Min(0f)] private float _maxFollowSpeed = 18f;
    [SerializeField, Min(0f)] private float _maxThrowSpeed = 3f;
    [SerializeField, Min(0f)] private float _rotationSharpness = 8f;
    [SerializeField, Min(0f)] private float _tiltPerSpeed = 0.06f;
    [SerializeField, Min(0f)] private float _maxTilt = 0.5f;

    private Rigidbody _rigidbody;
    private Vector3 _targetPoint;

    public event Action Grabbed;
    public event Action Released;

    public bool IsHeld { get; private set; }
    public Vector3 LocalGripPoint { get; private set; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (IsHeld == false)
            return;

        FollowTarget();
        TiltTowardsMovement();
    }

    public void Grab(Vector3 gripPoint)
    {
        IsHeld = true;
        LocalGripPoint = transform.InverseTransformPoint(gripPoint);
        _targetPoint = gripPoint;
        _rigidbody.useGravity = false;
        _rigidbody.WakeUp();
        
        Grabbed?.Invoke();
    }

    public void MoveTo(Vector3 targetPoint)
    {
        _targetPoint = targetPoint;
    }

    public void Release()
    {
        IsHeld = false;
        LocalGripPoint = Vector3.zero;
        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = Vector3.ClampMagnitude(_rigidbody.linearVelocity, _maxThrowSpeed);
        Released?.Invoke();
    }

    private void FollowTarget()
    {
        Vector3 gripPoint = _rigidbody.position + _rigidbody.rotation * LocalGripPoint;
        Vector3 velocity = (_targetPoint - gripPoint) * _followSharpness;

        _rigidbody.linearVelocity = Vector3.ClampMagnitude(velocity, _maxFollowSpeed);
    }

    private void TiltTowardsMovement()
    {
        Vector3 velocity = _rigidbody.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        Vector3 tilt = Vector3.ClampMagnitude(horizontalVelocity * _tiltPerSpeed, _maxTilt);
        Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, Vector3.up + tilt);
        Quaternion difference = targetRotation * Quaternion.Inverse(_rigidbody.rotation);

        difference.ToAngleAxis(out float angle, out Vector3 axis);

        if (angle > HalfTurn)
            angle -= FullTurn;

        _rigidbody.angularVelocity = axis * (angle * Mathf.Deg2Rad * _rotationSharpness);
    }
}
