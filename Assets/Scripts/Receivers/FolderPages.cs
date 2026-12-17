using System;
using UnityEngine;

public class FolderPages : DropReceiver
{
    [SerializeField] private Transform _rings;
    [SerializeField] private BoxCollider _stackCollider;
    [SerializeField, Min(1)] private int _maxPageCount = 12;
    [SerializeField, Min(0.001f)] private float _pageSpacing = 0.03f;

    public event Action Filled;

    public int PageCount { get; private set; }

    private void Awake()
    {
        ResizeStack();
    }

    public override bool CanReceive(DeskItem item)
    {
        return PageCount < _maxPageCount && item is PaperItem paper && paper.CanBeFiled;
    }

    protected override void Accept(DeskItem item)
    {
        PaperItem paper = (PaperItem)item;
        Vector3 pagePosition = Vector3.up * (PageCount * _pageSpacing) - paper.Perforation.HolesCenter;

        paper.Placement.AttachTo(_rings, pagePosition);
        PageCount++;
        ResizeStack();

        if (PageCount == _maxPageCount)
            Filled?.Invoke();
    }

    private void ResizeStack()
    {
        float height = PageCount * _pageSpacing;
        Vector3 size = _stackCollider.size;
        Vector3 center = _stackCollider.center;

        size.y = height;
        center.y = height / 2f;

        _stackCollider.size = size;
        _stackCollider.center = center;
        _stackCollider.enabled = PageCount > 0;
    }
}
