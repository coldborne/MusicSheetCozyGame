using System;
using UnityEngine;

public class Perforation : MonoBehaviour
{
    [SerializeField] private Vector3 _holesCenter;

    public event Action Punched;

    public bool IsPunched { get; private set; }
    public Vector3 HolesCenter => _holesCenter;

    public void Punch()
    {
        if (IsPunched)
            return;

        IsPunched = true;
        Punched?.Invoke();
    }
}
