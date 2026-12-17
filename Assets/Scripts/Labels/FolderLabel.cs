using System;
using UnityEngine;

public class FolderLabel : MonoBehaviour
{
    [SerializeField] private string _text;

    public event Action TextChanged;

    public string Text => _text;

    public void SetText(string text)
    {
        _text = text;
        TextChanged?.Invoke();
    }
}
