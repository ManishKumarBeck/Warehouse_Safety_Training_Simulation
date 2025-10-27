using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WarehouseTimerUI : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float timeLimitInSeconds = 300f; // 5 minutes

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject timesUpPanel; // A panel to show on failure
    
    [Header("Avatar Guide")]
    public AvatarGuide avatar; 
    public AudioClip oneMinuteWarningClip;
    private bool _oneMinuteWarningGiven = false;

    private float _timeRemaining;
    private bool _timerIsRunning = false;

    void Start()
    {
        if (timerText == null || timesUpPanel == null)
        {
            Debug.LogError("Missing UI references in the WarehouseTimerUI script.");
            return;
        }

        _timeRemaining = timeLimitInSeconds;
        _timerIsRunning = true;
        timesUpPanel.SetActive(false);
    }

    void Update()
    {
        if (_timerIsRunning)
        {
            if (_timeRemaining > 0)
            {
                _timeRemaining -= Time.deltaTime;
                DisplayTime(_timeRemaining);
                
                if (!_oneMinuteWarningGiven && _timeRemaining <= 60f)
                {
                    _oneMinuteWarningGiven = true;
                    if (avatar != null && oneMinuteWarningClip != null)
                    {
                        if (avatar.isActiveAndEnabled == false)
                        {
                            avatar.enabled = true;
                        }
                        
                        avatar.PlayInstruction(oneMinuteWarningClip);
                    }
                }
                
            }
            else
            {
                // TIME'S UP
                _timeRemaining = 0;
                _timerIsRunning = false;
                DisplayTime(_timeRemaining);

                // Show failure panel
                timesUpPanel.SetActive(true);
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        if (timeToDisplay < 0) timeToDisplay = 0;

        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}