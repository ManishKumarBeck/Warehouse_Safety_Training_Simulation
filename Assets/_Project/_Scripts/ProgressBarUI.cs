using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class ProgressBarUI : MonoBehaviour
{
    private Slider _progressBar;

    private void Awake()
    {
        _progressBar = GetComponent<Slider>();
    }

    private void Start()
    {
        var manager = ProgressManager.Instance;
        if (ProgressManager.Instance != null)
        {
            
            ProgressManager.Instance.OnProgressUpdated.AddListener(UpdateProgressBar);
            
            
            UpdateProgressBar(ProgressManager.Instance.CurrentProgress);
        }
        else
        {
            Debug.LogError("ProgressManager not found in scene!");
        }
    }

    private void OnDestroy()
    {
        var manager = ProgressManager.Instance;
        if (manager != null)
        {
            manager.OnProgressUpdated.RemoveListener(UpdateProgressBar);
        }
    }

    public void UpdateProgressBar(float progress)
    {
        if (_progressBar != null)
            _progressBar.value = progress;
    }
}