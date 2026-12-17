using UnityEngine;

[RequireComponent(typeof(Perforation))]
public abstract class PaperItem : DeskItem
{
    public Perforation Perforation { get; private set; }

    public virtual bool CanBeFiled => Perforation.IsPunched;

    protected override void Awake()
    {
        base.Awake();
        Perforation = GetComponent<Perforation>();
    }
}
