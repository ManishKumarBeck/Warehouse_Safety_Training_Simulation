using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SceneAudioManager : MonoBehaviour
{
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        InteractableItem.OnItemHovered += PlayNarration;
        InspectionController.OnInspectionClosed += StopNarration;
    }

    private void OnDisable()
    {
        InteractableItem.OnItemHovered -= PlayNarration;
        InspectionController.OnInspectionClosed -= StopNarration;
    }

    private void StopNarration()
    {
        if (_audioSource != null)
        {
            _audioSource.Stop();
        }
    }

    private void PlayNarration(AudioClip clip)
    {
        if (_audioSource == null || clip == null)
            return;

        _audioSource.Stop();
        _audioSource.PlayOneShot(clip);
    }
}