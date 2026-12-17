using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Draggable))]
public class PaperAirflow : MonoBehaviour
{
    [SerializeField] private Wind _wind;
    [SerializeField, Min(0f)] private float _exposureChangeSpeed = 4f;
    [SerializeField, Min(0f)] private float _contactMemoryTime = 0.1f;

    private Rigidbody _rigidbody;
    private Draggable _draggable;
    private float _lastContactTime = float.NegativeInfinity;

    public float Exposure { get; private set; }
    public Vector3 RelativeVelocity { get; private set; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _draggable = GetComponent<Draggable>();
    }

    private void FixedUpdate()
    {
        float targetExposure = IsInAir() ? 1f : 0f;
        Exposure = Mathf.MoveTowards(Exposure, targetExposure, _exposureChangeSpeed * Time.fixedDeltaTime);

        Vector3 airVelocity = _wind.GetVelocity(_rigidbody.position) - _rigidbody.linearVelocity;
        RelativeVelocity = airVelocity * Exposure;
    }

    private void OnCollisionStay()
    {
        _lastContactTime = Time.fixedTime;
    }

    private bool IsInAir()
    {
        if (_draggable.IsHeld)
            return true;

        if (_rigidbody.isKinematic || _rigidbody.IsSleeping())
            return false;

        return Time.fixedTime - _lastContactTime > _contactMemoryTime;
    }
}
