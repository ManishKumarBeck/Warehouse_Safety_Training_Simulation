using UnityEngine;
using UnityEngine.Events;

public class ProgressManager : PersistentSingleton<ProgressManager>
{
    public UnityEvent<float> OnProgressUpdated = new UnityEvent<float>();
    public float CurrentProgress { get; private set; } = 0f;

    //progress "checkpoints"
    private const float PROGRESS_START = 0.0f;
    private const float PROGRESS_CLASSROOM_COMPLETE = 0.33f;
    private const float PROGRESS_WAREHOUSE_COMPLETE = 0.66f;
    private const float PROGRESS_QUIZ_COMPLETE = 1.0f;

    private void Start()
    {
        var gm = GameManager.Instance;

        if (gm != null)
        {
            gm.OnClassroomComplete.AddListener(HandleClassroomComplete);
            gm.OnWarehouseTaskComplete.AddListener(HandleWarehouseComplete);
            gm.OnQuizPassed.AddListener(HandleQuizPassed);
        }
        else
        {
            Debug.LogError("GameManager not found in scene!");
        }

        UpdateProgress(PROGRESS_START);
    }

    private void OnDestroy()
    {
        base.OnDestroy();
        var gm = GameManager.Instance;

        if (gm != null)
        {
            gm.OnClassroomComplete.RemoveListener(HandleClassroomComplete);
            gm.OnWarehouseTaskComplete.RemoveListener(HandleWarehouseComplete);
            gm.OnQuizPassed.RemoveListener(HandleQuizPassed);
        }
    }

    private void HandleClassroomComplete()
    {
        UpdateProgress(PROGRESS_CLASSROOM_COMPLETE);
    }

    private void HandleWarehouseComplete()
    {
        UpdateProgress(PROGRESS_WAREHOUSE_COMPLETE);
    }

    private void HandleQuizPassed()
    {
        UpdateProgress(PROGRESS_QUIZ_COMPLETE);
    }

    private void UpdateProgress(float newProgress)
    {
        CurrentProgress = newProgress;
        OnProgressUpdated?.Invoke(newProgress);
        
    }
    
    
}