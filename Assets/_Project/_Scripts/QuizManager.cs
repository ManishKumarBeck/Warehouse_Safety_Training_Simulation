using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private List<QuizQuestion> questions = new List<QuizQuestion>();

    [Header("UI References")]
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private GameObject certificatePanel;
    [SerializeField] private GameObject retryPanel;

    [Header("Quiz UI Elements")]
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private TextMeshProUGUI[] answerText;
    [SerializeField] private Button[] answerButtons = new Button[4];

    private int _currentQuestionIndex;
    private int _correctAnswers;
    private const int MIN_PASS_SCORE = 2;

    void Start()
    {
        if (!ValidateReferences()) return;

        certificatePanel.SetActive(false);
        retryPanel.SetActive(false);

        StartQuiz();
    }

    private bool ValidateReferences()
    {
        if (quizPanel == null || certificatePanel == null || retryPanel == null)
        {
            Debug.LogError($"[{nameof(QuizManager)}] One or more UI panels are not assigned.");
            return false;
        }

        if (questionText == null)
        {
            Debug.LogError($"[{nameof(QuizManager)}] Question text reference not assigned.");
            return false;
        }

        if (answerButtons == null || answerButtons.Length == 0)
        {
            Debug.LogError($"[{nameof(QuizManager)}] No answer buttons assigned.");
            return false;
        }

        if (questions == null || questions.Count == 0)
        {
            Debug.LogError($"[{nameof(QuizManager)}] No quiz questions assigned.");
            return false;
        }

        return true;
    }

    public void StartQuiz()
    {
        _currentQuestionIndex = 0;
        _correctAnswers = 0;
        ShowQuestion(_currentQuestionIndex);
    }

    private void ShowQuestion(int index)
    {
        if (index >= questions.Count)
        {
            EndQuiz();
            return;
        }

        QuizQuestion q = questions[index];
        if (q == null)
        {
            Debug.LogWarning($"[{nameof(QuizManager)}] Question at index {index} is null.");
            EndQuiz();
            return;
        }

        questionText.text = q.questionText;

        for (int i = 0; i < answerText.Length; i++)
        {
            answerText[i].text = q.answers[i].text;
        }

        // Ensure we don't go out of bounds if answers < buttons
        int count = Mathf.Min(answerButtons.Length, q.answers.Length);

        for (int i = 0; i < count; i++)
        {
            var btn = answerButtons[i];
            if (btn == null) continue;

            Text btnText = btn.GetComponentInChildren<Text>();
            if (btnText != null)
                btnText.text = q.answers[i].text;

            int buttonIndex = i;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => AnswerClicked(buttonIndex));
        }

        // Disable any extra buttons beyond available answers
        for (int i = count; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] != null)
                answerButtons[i].gameObject.SetActive(false);
        }
    }

    private void AnswerClicked(int index)
    {
        var current = questions[_currentQuestionIndex];
        if (index < current.answers.Length && current.answers[index].isCorrect)
        {
            _correctAnswers++;
        }

        _currentQuestionIndex++;
        ShowQuestion(_currentQuestionIndex);
    }

    private void EndQuiz()
    {
        quizPanel.SetActive(false);

        if (_correctAnswers >= MIN_PASS_SCORE)
        {
            certificatePanel.SetActive(true);

            if (GameManager.Instance != null)
                GameManager.Instance.PassQuiz();
            else
                Debug.LogWarning($"[{nameof(QuizManager)}] GameManager instance not found.");
        }
        else
        {
            retryPanel.SetActive(true);
        }
    }
}
