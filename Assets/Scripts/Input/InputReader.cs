using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField, Range(0f, 0.1f)] private float _dragThreshold = 0.01f;

    private Vector2 _pressPosition;
    private Vector2 _lastPosition;
    private bool _isPressed;
    private bool _isDragging;

    public event Action<Vector2> Clicked;
    public event Action<Vector2> DragStarted;
    public event Action<Vector2> Dragged;
    public event Action<Vector2> DragEnded;

    private void Update()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null)
            return;

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame && IsPointerOverInterface() == false)
            BeginPress(position);

        if (_isPressed)
        {
            ReadMovement(position);

            if (pointer.press.isPressed == false)
            {
                EndPress(position);
            }
        }
    }

    private void BeginPress(Vector2 position)
    {
        _isPressed = true;
        _pressPosition = position;
        _lastPosition = position;
    }

    private void ReadMovement(Vector2 position)
    {
        float threshold = Screen.height * _dragThreshold;

        if (_isDragging == false && Vector2.Distance(position, _pressPosition) > threshold)
        {
            _isDragging = true;
            DragStarted?.Invoke(_pressPosition);
        }

        if (_isDragging && position != _lastPosition)
        {
            _lastPosition = position;
            Dragged?.Invoke(position);
        }
    }

    private void EndPress(Vector2 position)
    {
        bool wasDragging = _isDragging;
        _isPressed = false;
        _isDragging = false;

        if (wasDragging)
            DragEnded?.Invoke(position);
        else
            Clicked?.Invoke(position);
    }

    private bool IsPointerOverInterface()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
