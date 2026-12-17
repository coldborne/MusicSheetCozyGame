using System;
using System.Collections;
using UnityEngine;

public class TrashBin : DropReceiver
{
    private const float MinScale = 0.05f;

    [SerializeField] private Transform _opening;
    [SerializeField] private Transform _bottom;
    [SerializeField, Min(0.01f)] private float _swallowDuration = 0.25f;

    public event Action ItemDestroyed;
    public event Action ItemStartedDestroying;

    public override bool CanReceive(DeskItem item)
    {
        return true;
    }

    protected override void Accept(DeskItem item)
    {
        StartCoroutine(ThrowAway(item));
    }

    private IEnumerator ThrowAway(DeskItem item)
    {
        yield return item.Placement.AttachTo(_opening, Vector3.zero);
        
        ItemStartedDestroying?.Invoke();
        yield return Swallow(item.transform);

        Destroy(item.gameObject);
        ItemDestroyed?.Invoke();
    }

    private IEnumerator Swallow(Transform item)
    {
        float elapsedTime = 0f;

        while (elapsedTime < _swallowDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.SmoothStep(0f, 1f, elapsedTime / _swallowDuration);

            item.position = Vector3.Lerp(_opening.position, _bottom.position, progress);
            item.localScale = Vector3.one * Mathf.Lerp(1f, MinScale, progress);

            yield return null;
        }
    }
}
