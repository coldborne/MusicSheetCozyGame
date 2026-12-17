using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicSound : MonoBehaviour
{
    [SerializeField] private AudioClip[] _clips;
    private AudioSource _audioSource;

    private int _currentSongIndex;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _currentSongIndex = 0;
    }

    private void Update()
    {
        if (_audioSource.isPlaying == false)
        {
            PlaySound();
        }
    }

    private void PlaySound()
    {
        AudioClip clip = _clips[_currentSongIndex % _clips.Length];

        _audioSource.clip = clip;
        _audioSource.Play(); 
    }
}
