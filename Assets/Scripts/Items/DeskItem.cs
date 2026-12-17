using UnityEngine;

[RequireComponent(typeof(Draggable), typeof(Placement))]
public abstract class DeskItem : MonoBehaviour, ITakeable
{
    public Draggable Draggable { get; private set; }
    public Placement Placement { get; private set; }

    protected virtual void Awake()
    {
        Draggable = GetComponent<Draggable>();
        Placement = GetComponent<Placement>();
    }

    public DeskItem Take(Vector3 gripPoint)
    {
        return this;
    }
}
