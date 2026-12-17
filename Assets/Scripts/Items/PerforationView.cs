using UnityEngine;

[RequireComponent(typeof(Perforation))]
public class PerforationView : MonoBehaviour
{
    [SerializeField] private GameObject _holes;

    private Perforation _perforation;

    private void Awake()
    {
        _perforation = GetComponent<Perforation>();
        _holes.SetActive(_perforation.IsPunched);
    }

    private void OnEnable()
    {
        _perforation.Punched += ShowHoles;
    }

    private void OnDisable()
    {
        _perforation.Punched -= ShowHoles;
    }

    private void ShowHoles()
    {
        _holes.SetActive(true);
    }
}
