using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Placement : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float _duration = 0.35f;
    [SerializeField, Min(0f)] private float _arcHeight = 0.3f;

    private readonly List<Collider> _disabledColliders = new List<Collider>();

    private Rigidbody _rigidbody;
    private Transform _freeParent;
    private Coroutine _movement;

    public event Action Placed;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _freeParent = transform.parent;
    }

    public Coroutine AttachTo(Transform slot, Vector3 localPosition)
    {
        DisablePhysics();
        transform.SetParent(slot, true);

        if (_movement != null)
            StopCoroutine(_movement);

        _movement = StartCoroutine(MoveToSlot(localPosition));

        return _movement;
    }

    public void Detach()
    {
        transform.SetParent(_freeParent, true);
        EnablePhysics();
    }

    private IEnumerator MoveToSlot(Vector3 localPosition)
    {
        Vector3 startPosition = transform.localPosition;
        Quaternion startRotation = transform.localRotation;
        float elapsedTime = 0f;

        while (elapsedTime < _duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.SmoothStep(0f, 1f, elapsedTime / _duration);
            Vector3 arc = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * _arcHeight);

            transform.localPosition = Vector3.Lerp(startPosition, localPosition, progress) + arc;
            transform.localRotation = Quaternion.Slerp(startRotation, Quaternion.identity, progress);

            yield return null;
        }

        transform.SetLocalPositionAndRotation(localPosition, Quaternion.identity);
        _movement = null;
        Placed?.Invoke();
    }

    private void DisablePhysics()
    {
        if (_rigidbody.isKinematic == false)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        _rigidbody.isKinematic = true;
        _rigidbody.interpolation = RigidbodyInterpolation.None;
        DisableColliders();
    }

    private void EnablePhysics()
    {
        EnableColliders();
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.isKinematic = false;
    }

    private void DisableColliders()
    {
        foreach (Collider itemCollider in GetComponentsInChildren<Collider>())
        {
            if (itemCollider.enabled == false)
                continue;

            itemCollider.enabled = false;
            _disabledColliders.Add(itemCollider);
        }
    }

    private void EnableColliders()
    {
        foreach (Collider itemCollider in _disabledColliders)
            itemCollider.enabled = true;

        _disabledColliders.Clear();
    }
}
