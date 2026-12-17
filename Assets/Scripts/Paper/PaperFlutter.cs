using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class PaperFlutter : MonoBehaviour
{
    private const float CalmSpeed = 0.01f;

    [SerializeField, Min(0f)] private float _responsiveness = 8f;
    [SerializeField, Min(0f)] private float _bendPerSpeed = 0.09f;
    [SerializeField, Min(0f)] private float _curlPerSpeed = 0.05f;
    [SerializeField, Min(0f)] private float _ripplePerSpeed = 0.035f;
    [SerializeField, Min(0f)] private float _maxBend = 0.4f;
    [SerializeField, Min(0f)] private float _maxRipple = 0.12f;
    [SerializeField, Min(0f)] private float _rippleDensity = 5f;
    [SerializeField, Min(0f)] private float _rippleSpeed = 5f;
    [SerializeField, Min(0f)] private float _rippleSpeedPerAirSpeed = 1.5f;

    private PaperAirflow _airflow;
    private Draggable _draggable;
    private Mesh _mesh;
    private Vector3[] _restVertices;
    private Vector3[] _bentVertices;
    private Vector3 _air;
    private Vector3 _gripPoint;
    private float _ripplePhase;
    private float _halfDiagonal;
    private Vector3 _airDirection;
    private float _bend;
    private float _curl;
    private float _ripple;

    public bool IsFlat { get; private set; } = true;

    private void Awake()
    {
        _airflow = GetComponentInParent<PaperAirflow>();
        _draggable = GetComponentInParent<Draggable>();

        _mesh = GetComponent<MeshFilter>().mesh;
        _mesh.MarkDynamic();
        _restVertices = _mesh.vertices;
        _bentVertices = _mesh.vertices;

        Vector3 halfSize = Vector3.Scale(_mesh.bounds.extents, transform.localScale);
        _halfDiagonal = new Vector2(halfSize.x, halfSize.z).magnitude;
    }

    private void OnDestroy()
    {
        Destroy(_mesh);
    }

    private void LateUpdate()
    {
        FollowAir();

        if (_air.magnitude > CalmSpeed)
            Bend();
        else if (IsFlat == false)
            Flatten();
    }

    public float GetHeight(Vector3 worldPoint)
    {
        if (IsFlat)
            return 0f;

        Vector3 localPoint = transform.InverseTransformPoint(worldPoint);

        return CalculateHeight(Vector3.Scale(localPoint, transform.localScale));
    }

    private void FollowAir()
    {
        float blend = 1f - Mathf.Exp(-_responsiveness * Time.deltaTime);
        Vector3 localAir = transform.InverseTransformDirection(_airflow.RelativeVelocity);

        _air = Vector3.Lerp(_air, localAir, blend);
        _gripPoint = Vector3.Lerp(_gripPoint, GetLocalGripPoint(), blend);
        _ripplePhase += (_rippleSpeed + _air.magnitude * _rippleSpeedPerAirSpeed) * Time.deltaTime;
    }

    private Vector3 GetLocalGripPoint()
    {
        Vector3 worldGripPoint = _draggable.transform.TransformPoint(_draggable.LocalGripPoint);
        Vector3 gripPoint = transform.InverseTransformPoint(worldGripPoint);

        return Vector3.Scale(gripPoint, transform.localScale);
    }

    private void Bend()
    {
        PrepareShape();

        for (int i = 0; i < _restVertices.Length; i++)
        {
            Vector3 flatPoint = Vector3.Scale(_restVertices[i], transform.localScale);
            _bentVertices[i].y = _restVertices[i].y + CalculateHeight(flatPoint) / transform.localScale.y;
        }

        ApplyVertices(_bentVertices);
        IsFlat = false;
    }

    private void PrepareShape()
    {
        Vector3 airAlongSurface = new Vector3(_air.x, 0f, _air.z);

        _airDirection = airAlongSurface.normalized;
        _bend = _air.y * _bendPerSpeed;
        _curl = airAlongSurface.magnitude * _curlPerSpeed;
        _ripple = Mathf.Min(_air.magnitude * _ripplePerSpeed, _maxRipple);
    }

    private float CalculateHeight(Vector3 flatPoint)
    {
        Vector3 offset = flatPoint - _gripPoint;
        offset.y = 0f;

        float distance = offset.magnitude / _halfDiagonal;
        float looseness = Mathf.Min(distance * distance, 1f);
        float downwindDistance = Vector3.Dot(offset, _airDirection);

        float shape = Mathf.Clamp(_bend + downwindDistance * _curl, -_maxBend, _maxBend);
        float wave = Mathf.Sin(downwindDistance * _rippleDensity - _ripplePhase) * _ripple;

        return (shape + wave) * looseness;
    }

    private void Flatten()
    {
        ApplyVertices(_restVertices);
        IsFlat = true;
    }

    private void ApplyVertices(Vector3[] vertices)
    {
        _mesh.SetVertices(vertices);
        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
    }
}
