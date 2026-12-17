using UnityEngine;

[RequireComponent(typeof(SleevePocket))]
public class Sleeve : PaperItem
{
    private SleevePocket _pocket;

    public override bool CanBeFiled => base.CanBeFiled && _pocket.IsEmpty == false;

    protected override void Awake()
    {
        base.Awake();
        _pocket = GetComponent<SleevePocket>();
    }
}
