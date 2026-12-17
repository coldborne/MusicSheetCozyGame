using System.Collections;
using UnityEngine;

public class PunchLever : MonoBehaviour
{
    [SerializeField] private float _raisedAngle = -20f;
    [SerializeField] private float _pressedAngle = -8f;
    [SerializeField, Min(0.01f)] private float _pressDuration = 0.15f;
    [SerializeField, Min(0.01f)] private float _raiseDuration = 0.25f;

    private void Awake()
    {
        SetAngle(_raisedAngle);
    }

    public Coroutine Press()
    {
        return StartCoroutine(Rotate(_raisedAngle, _pressedAngle, _pressDuration));
    }

    public Coroutine Raise()
    {
        return StartCoroutine(Rotate(_pressedAngle, _raisedAngle, _raiseDuration));
    }

    private IEnumerator Rotate(float startAngle, float endAngle, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            SetAngle(Mathf.SmoothStep(startAngle, endAngle, elapsedTime / duration));

            yield return null;
        }
    }

    private void SetAngle(float angle)
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
