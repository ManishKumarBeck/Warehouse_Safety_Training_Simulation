using UnityEngine;
using UnityEngine.Video;

public class VideoLoader : MonoBehaviour
{
    public VideoPlayer player;

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        player.url = Application.streamingAssetsPath + "/safety_briefing.mp4";
#else
        player.url = System.IO.Path.Combine(Application.streamingAssetsPath, "safety_briefing.mp4");
#endif
        player.isLooping = true;
        player.SetDirectAudioMute(0, true);
        player.Play();
    }
}