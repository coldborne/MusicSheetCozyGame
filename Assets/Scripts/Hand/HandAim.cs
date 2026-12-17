using System;
using UnityEngine;

public class HandAim : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField, Min(1f)] private float _maxDistance = 100f;
    [SerializeField, Min(0.01f)] private float _receiverSearchRadius = 0.3f;

    public Ray GetRay(Vector2 screenPosition)
    {
        return _camera.ScreenPointToRay(screenPosition);
    }

    public bool TryFind<T>(Vector2 screenPosition, out T found, out Vector3 point)
        where T : class
    {
        RaycastHit[] hits = Physics.RaycastAll(GetRay(screenPosition), _maxDistance);

        return TryFindNearest(hits, candidate => true, out found, out point);
    }

    public bool TryFindReceiver(Vector2 screenPosition, DeskItem item, out DropReceiver receiver)
    {
        RaycastHit[] hits = Physics.SphereCastAll(GetRay(screenPosition), _receiverSearchRadius, _maxDistance);

        return TryFindNearest(hits, candidate => candidate.CanReceive(item), out receiver, out _);
    }

    private bool TryFindNearest<T>(RaycastHit[] hits, Predicate<T> isSuitable, out T nearest, out Vector3 point)
        where T : class
    {
        float nearestDistance = float.MaxValue;
        nearest = null;
        point = Vector3.zero;

        foreach (RaycastHit hit in hits)
        {
            if (hit.distance < nearestDistance)
            {
                T candidate = hit.collider.GetComponentInParent<T>();

                if (candidate != null && isSuitable(candidate))
                {
                    nearestDistance = hit.distance;
                    nearest = candidate;
                    point = hit.point;
                }
            }
        }

        return nearest != null;
    }
}
