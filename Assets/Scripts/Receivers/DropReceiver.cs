using System;
using UnityEngine;

public abstract class DropReceiver : MonoBehaviour
{
    public event Action<DeskItem> Received;

    public abstract bool CanReceive(DeskItem item);

    public void Receive(DeskItem item)
    {
        Accept(item);
        Received?.Invoke(item);
    }

    protected abstract void Accept(DeskItem item);
}
