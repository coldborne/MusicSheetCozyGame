using System;
using System.Collections;
using UnityEngine;

public class HolePunch : DropReceiver
{
    [SerializeField] private PunchLever _lever;
    [SerializeField] private Transform _slot;
    [SerializeField] private Transform _exit;

    private bool _isBusy;

    public event Action Punched;

    public override bool CanReceive(DeskItem item)
    {
        return _isBusy == false && item is PaperItem paper && paper.Perforation.IsPunched == false;
    }

    protected override void Accept(DeskItem item)
    {
        StartCoroutine(PunchPaper((PaperItem)item));
    }

    private IEnumerator PunchPaper(PaperItem paper)
    {
        Vector3 paperPosition = -paper.Perforation.HolesCenter;
        _isBusy = true;

        yield return paper.Placement.AttachTo(_slot, paperPosition);
        yield return _lever.Press();

        paper.Perforation.Punch();
        Punched?.Invoke();

        yield return _lever.Raise();
        yield return paper.Placement.AttachTo(_exit, paperPosition);

        paper.Placement.Detach();
        _isBusy = false;
    }
}
