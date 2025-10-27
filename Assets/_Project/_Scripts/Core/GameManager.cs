using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class GameManager : PersistentSingleton<GameManager>
{
    public const string CLASSROOM_SCENE = "Scene_01_Classroom";
    public const string WAREHOUSE_SCENE = "Scene_02_Warehouse";

    public enum GameState { MainMenu, Classroom, Warehouse, Quiz, Complete }
    public GameState CurrentState { get; private set; }

    [Header("Scene Events")]
    public UnityEvent OnClassroomComplete = new UnityEvent();
    public UnityEvent OnWarehouseTaskComplete = new UnityEvent();
    public UnityEvent OnQuizPassed = new UnityEvent();

    protected override void Awake()
    {
        base.Awake();
        CurrentState = GameState.Classroom;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void CompleteClassroom()
    {
        if (CurrentState != GameState.Classroom) return;
        CurrentState = GameState.Warehouse;
        OnClassroomComplete?.Invoke();
        LoadScene(WAREHOUSE_SCENE);
    }

    public void CompleteWarehouseTask()
    {
        if (CurrentState != GameState.Warehouse) return;
        CurrentState = GameState.Quiz;
        OnWarehouseTaskComplete?.Invoke();
    }

    public void PassQuiz()
    {
        if (CurrentState != GameState.Quiz) return;
        CurrentState = GameState.Complete;
        OnQuizPassed?.Invoke();
    }

    public void RetryWarehouse()
    {
        CurrentState = GameState.Warehouse;
        LoadScene(WAREHOUSE_SCENE);
    }
    
    protected override void OnApplicationQuit()
    {
        base.OnApplicationQuit();
    }

    public void QuitApplication()
    {
        Application.Quit();
    }
    
    private void OnDestroy()
    {
        base.OnDestroy();
    }
}