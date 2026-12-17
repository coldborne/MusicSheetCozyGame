using TMPro;
using UnityEngine;

[RequireComponent(typeof(FolderLabel))]
public class FolderLabelView : MonoBehaviour
{
    [SerializeField] private TMP_Text _textView;

    private FolderLabel _label;

    private void Awake()
    {
        _label = GetComponent<FolderLabel>();
    }

    private void OnEnable()
    {
        _label.TextChanged += ShowText;
        ShowText();
    }

    private void OnDisable()
    {
        _label.TextChanged -= ShowText;
    }

    private void ShowText()
    {
        _textView.text = _label.Text;
    }
}
