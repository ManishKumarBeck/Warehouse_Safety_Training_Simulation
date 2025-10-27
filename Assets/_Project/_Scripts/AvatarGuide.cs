using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class AvatarGuide : MonoBehaviour
{
    private AudioSource _audioSource;

    private void Awake()
    {
        
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayInstruction(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning($"{nameof(AvatarGuide)}: Tried to play a null AudioClip.");
            return;
        }
        
        StopAllCoroutines();
        _audioSource.Stop();
        gameObject.SetActive(true);
        StartCoroutine(PlayInstructionRoutine(clip));
    }

    private IEnumerator PlayInstructionRoutine(AudioClip clip)
    {
        
        
        _audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        
        gameObject.SetActive(false);
    }
}