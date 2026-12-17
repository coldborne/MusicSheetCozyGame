using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BinSound : MonoBehaviour
{
    [SerializeField] private TrashBin _bin;
    [SerializeField] private AudioClip _clip;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = _clip;
    }

    private void OnEnable()
    {
        _bin.ItemStartedDestroying += PlaySound;
    }

    private void OnDisable()
    {
        _bin.ItemStartedDestroying -= PlaySound;
    }

    private void PlaySound()
    {
        _audioSource.Play(); 
    }
}
