using UnityEngine;

public class SleevePocket : DropReceiver
{
    [SerializeField] private Transform _slot;

    private MusicSheet _musicSheet;

    public bool IsEmpty => _musicSheet == null;

    public override bool CanReceive(DeskItem item)
    {
        return IsEmpty && item is MusicSheet;
    }

    protected override void Accept(DeskItem item)
    {
        _musicSheet = (MusicSheet)item;
        _musicSheet.Placement.AttachTo(_slot, Vector3.zero);
    }
}
