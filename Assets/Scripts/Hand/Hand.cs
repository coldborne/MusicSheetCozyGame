using System;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private HandAim _aim;
    [SerializeField] private CarryArea _carryArea;

    private DeskItem _heldItem;

    public event Action<DeskItem> ItemTaken;
    public event Action<DeskItem> ItemDropped;
    public event Action<DeskItem, DropReceiver> ItemPlaced;

    private void OnEnable()
    {
        _inputReader.DragStarted += TakeItem;
        _inputReader.Dragged += CarryItem;
        _inputReader.DragEnded += ReleaseItem;
    }

    private void OnDisable()
    {
        _inputReader.DragStarted -= TakeItem;
        _inputReader.Dragged -= CarryItem;
        _inputReader.DragEnded -= ReleaseItem;

        if (_heldItem != null)
            DropItem();
    }

    private void TakeItem(Vector2 screenPosition)
    {
        if (_heldItem != null)
            return;

        if (_aim.TryFind(screenPosition, out ITakeable takeable, out Vector3 gripPoint) == false)
            return;

        DeskItem item = takeable.Take(gripPoint);
        _heldItem = item;
        _heldItem.Draggable.Grab(gripPoint);
        CarryItem(screenPosition);
        ItemTaken?.Invoke(item);
    }

    private void CarryItem(Vector2 screenPosition)
    {
        if (_heldItem == null)
            return;

        Ray ray = _aim.GetRay(screenPosition);
        _heldItem.Draggable.MoveTo(_carryArea.GetPoint(ray));
    }

    private void ReleaseItem(Vector2 screenPosition)
    {
        if (_heldItem == null)
            return;

        if (_aim.TryFindReceiver(screenPosition, _heldItem, out DropReceiver receiver))
            PlaceItem(receiver);
        else
            DropItem();
    }

    private void PlaceItem(DropReceiver receiver)
    {
        DeskItem item = LetGo();
        receiver.Receive(item);
        ItemPlaced?.Invoke(item, receiver);
    }

    private void DropItem()
    {
        DeskItem item = LetGo();
        ItemDropped?.Invoke(item);
    }

    private DeskItem LetGo()
    {
        DeskItem item = _heldItem;
        _heldItem = null;
        item.Draggable.Release();

        return item;
    }
}
