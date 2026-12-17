using System;
using UnityEngine;

public abstract class ItemStand<TItem> : MonoBehaviour, ITakeable
    where TItem : DeskItem
{
    [SerializeField] private TItem _prefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _container;

    public event Action<TItem> ItemCreated;

    public DeskItem Take(Vector3 gripPoint)
    {
        gripPoint.y = _spawnPoint.position.y;

        TItem item = Instantiate(_prefab, gripPoint, Quaternion.identity, _container);
        Prepare(item);
        ItemCreated?.Invoke(item);

        return item;
    }

    protected virtual void Prepare(TItem item)
    {
    }
}
