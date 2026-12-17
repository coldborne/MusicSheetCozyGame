using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HolePunchSound : MonoBehaviour
{
    [SerializeField] private HolePunch _holepunch;
    [SerializeField] private AudioClip _clip;
    private AudioSource _audiosource;

    private void Awake()
    {
        _audiosource = GetComponent<AudioSource>();
        _audiosource.clip = _clip;
    }

    private void OnEnable()
    {
        _holepunch.Punched += PlaySound;
    }

    private void OnDisable()
    {
        _holepunch.Punched -= PlaySound;
    }

    private void PlaySound()
    {
        _audiosource.Play();
    }
}
