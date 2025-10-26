using UnityEngine;
using System.Runtime.InteropServices; // Needed for DllImport

public class LMSManager : PersistentSingleton<LMSManager>
{
    // --- JS Bridge ---
    [DllImport("__Internal")]
    private static extern void JS_InitializeLMS();

    [DllImport("__Internal")]
    private static extern void JS_SetCourseCompleted();

    [DllImport("__Internal")]
    private static extern void JS_SetProgress(float progress); // 0.0 to 1.0

    [DllImport("__Internal")]
    private static extern void JS_SetScore(int raw, int min, int max);

    private bool _isInitialized = false;

    void Start()
    {
        // Only initialize for WebGL builds
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            JS_InitializeLMS();
            _isInitialized = true;
        }

        SubscribeToEvents();
    }

    void SubscribeToEvents()
    {
        // Safely subscribe to events, checking if instances exist
        if (ProgressManager.Instance != null)
        {
            ProgressManager.Instance.OnProgressUpdated.AddListener(HandleProgressUpdate);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnQuizPassed.AddListener(HandleQuizPassed);
        }
    }

    // --- Event Handlers ---

    void HandleProgressUpdate(float progress)
    {
        if (!_isInitialized) return;
        JS_SetProgress(progress);
    }

    void HandleQuizPassed()
    {
        if (!_isInitialized) return;

        // Mock score data, should be replaced with real values
        int mockScore = 2;
        int maxScore = 3;

        JS_SetScore(mockScore, 0, maxScore);
        JS_SetCourseCompleted();
    }

    // Ensure that we unsubscribe from events on destruction to avoid potential memory leaks
    void OnDestroy()
    {
        if (ProgressManager.Instance != null)
        {
            ProgressManager.Instance.OnProgressUpdated.RemoveListener(HandleProgressUpdate);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnQuizPassed.RemoveListener(HandleQuizPassed);
        }
    }
}
