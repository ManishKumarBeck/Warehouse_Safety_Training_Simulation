using UnityEngine;

[System.Serializable]
public class Answers
{
    public string text;
    public bool isCorrect;
}

[CreateAssetMenu(fileName = "NewQuestion", menuName = "Training/Quiz Question")]
public class QuizQuestion : ScriptableObject
{
    [TextArea] public string questionText;
    public Answers[] answers = new Answers[4]; // Array of 4 answers
}