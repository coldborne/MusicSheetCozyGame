using TMPro;
using UnityEngine;

public class LabelWindow : MonoBehaviour
{
    [SerializeField] private TMP_InputField _inputField;

    private FolderLabel _label;

    private void Awake()
    {
        _inputField.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _inputField.onValueChanged.AddListener(WriteText);
        _inputField.onEndEdit.AddListener(Close);
    }

    private void OnDisable()
    {
        _inputField.onValueChanged.RemoveListener(WriteText);
        _inputField.onEndEdit.RemoveListener(Close);
    }

    public void Open(FolderLabel label)
    {
        _label = label;
        _inputField.gameObject.SetActive(true);
        _inputField.SetTextWithoutNotify(label.Text);
        _inputField.Select();
        _inputField.ActivateInputField();
    }

    private void WriteText(string text)
    {
        if (_label != null)
            _label.SetText(text);
    }

    private void Close(string text)
    {
        if (_label == null)
            return;

        _label.SetText(text);
        _label = null;
        _inputField.gameObject.SetActive(false);
    }
}
