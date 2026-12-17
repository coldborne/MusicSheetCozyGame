using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(PaperAirflow))]
public class PaperAerodynamics : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _surfaceDrag = 14f;
    [SerializeField, Min(0f)] private float _edgeDrag = 0.3f;
    [SerializeField, Min(0f)] private float _pressureShiftPerSpeed = 0.08f;
    [SerializeField, Min(0f)] private float _maxPressureShift = 0.12f;
    [SerializeField, Min(0f)] private float _faceUpStrength = 14f;

    private Rigidbody _rigidbody;
    private PaperAirflow _airflow;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _airflow = GetComponent<PaperAirflow>();
    }

    private void FixedUpdate()
    {
        if (_rigidbody.isKinematic || _airflow.Exposure <= 0f)
            return;

        Vector3 normal = _rigidbody.rotation * Vector3.up;

        ApplyAirPressure(normal);
        TurnFaceUp(normal);
    }

    private void ApplyAirPressure(Vector3 normal)
    {
        Vector3 air = _airflow.RelativeVelocity;
        Vector3 airAcrossSurface = Vector3.Project(air, normal);
        Vector3 airAlongSurface = air - airAcrossSurface;

        Vector3 acceleration = airAcrossSurface * _surfaceDrag + airAlongSurface * _edgeDrag;
        Vector3 pressureShift = Vector3.ClampMagnitude(-airAlongSurface * _pressureShiftPerSpeed, _maxPressureShift);
        Vector3 pressureCenter = _rigidbody.worldCenterOfMass + pressureShift;

        _rigidbody.AddForceAtPosition(acceleration, pressureCenter, ForceMode.Acceleration);
    }

    private void TurnFaceUp(Vector3 normal)
    {
        Vector3 torque = Vector3.Cross(normal, Vector3.up) * (_faceUpStrength * _airflow.Exposure);

        _rigidbody.AddTorque(torque, ForceMode.Acceleration);
    }
}
