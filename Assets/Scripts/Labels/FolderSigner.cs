using UnityEngine;

public class FolderSigner : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private HandAim _aim;
    [SerializeField] private LabelWindow _window;

    private void OnEnable()
    {
        _inputReader.Clicked += SignFolder;
    }

    private void OnDisable()
    {
        _inputReader.Clicked -= SignFolder;
    }

    private void SignFolder(Vector2 screenPosition)
    {
        if (_aim.TryFind(screenPosition, out FolderLabel label, out _))
            _window.Open(label);
    }
}
