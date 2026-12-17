using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Sound : MonoBehaviour
{
    [SerializeField] private Hand _hand;
    [SerializeField] private AudioClip[] _clips;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _hand.ItemTaken += PlaySound;
        _hand.ItemDropped += PlaySound;
    }

    private void OnDisable()
    {
        _hand.ItemTaken -= PlaySound;
        _hand.ItemDropped -= PlaySound;
    }

    private void PlaySound(DeskItem item)
    {
        if (item is MusicSheet)
        {
            _audioSource.clip = _clips[0];
        }
        else if (item is Sleeve)
        {
            _audioSource.clip = _clips[1];
        }
        else if (item is Folder)
        {
            _audioSource.clip = _clips[2];
        }

        _audioSource.Play(); 
    }
}
