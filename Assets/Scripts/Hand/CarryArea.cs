using UnityEngine;

public class CarryArea : MonoBehaviour
{
    [SerializeField] private Vector2 _size = new Vector2(12f, 6f);
    [SerializeField, Min(0f)] private float _height = 1f;

    private Vector3 Center => transform.position + Vector3.up * _height;

    public Vector3 GetPoint(Ray ray)
    {
        Vector3 center = Center;
        Plane plane = new Plane(Vector3.up, center);

        if (plane.Raycast(ray, out float distance) == false)
            return center;

        Vector3 point = ray.GetPoint(distance);
        Vector2 halfSize = _size / 2f;

        point.x = Mathf.Clamp(point.x, center.x - halfSize.x, center.x + halfSize.x);
        point.z = Mathf.Clamp(point.z, center.z - halfSize.y, center.z + halfSize.y);

        return point;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(Center, new Vector3(_size.x, 0f, _size.y));
    }
}
