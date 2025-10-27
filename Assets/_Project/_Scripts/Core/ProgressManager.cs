using UnityEngine;
using UnityEngine.Events;

public class ProgressManager : PersistentSingleton<ProgressManager>
{
    
    [SerializeField] private int totalProgressSteps = 9;

    public UnityEvent<float> OnProgressUpdated = new UnityEvent<float>();

    public float CurrentProgress { get; private set; } = 0f;

    private int _currentProgressStep = 0;

    public void MarkStepComplete()
    {
        if (_currentProgressStep >= totalProgressSteps)
            return;

        _currentProgressStep++;

        float newProgress = (float)_currentProgressStep / totalProgressSteps;
        UpdateProgress(newProgress);
    }

    private void UpdateProgress(float newProgress)
    {
        CurrentProgress = newProgress;
        OnProgressUpdated.Invoke(CurrentProgress);
    }
}