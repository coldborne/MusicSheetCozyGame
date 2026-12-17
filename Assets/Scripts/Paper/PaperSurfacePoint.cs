using UnityEngine;

[DefaultExecutionOrder(1)]
public class PaperSurfacePoint : MonoBehaviour
{
    private const float SampleDistance = 0.05f;

    [SerializeField] private PaperFlutter _flutter;

    private Vector3 _restPosition;

    private void Awake()
    {
        _restPosition = transform.localPosition;
    }

    private void LateUpdate()
    {
        Vector3 center = GetSurfacePosition(Vector3.zero);
        Vector3 right = GetSurfacePosition(Vector3.right * SampleDistance);
        Vector3 forward = GetSurfacePosition(Vector3.forward * SampleDistance);
        Vector3 normal = Vector3.Cross(forward - center, right - center);

        transform.localPosition = center;
        transform.localRotation = Quaternion.FromToRotation(Vector3.up, normal);
    }

    private Vector3 GetSurfacePosition(Vector3 offset)
    {
        Vector3 position = _restPosition + offset;
        float height = _flutter.GetHeight(transform.parent.TransformPoint(position));

        return position + Vector3.up * height;
    }
}
