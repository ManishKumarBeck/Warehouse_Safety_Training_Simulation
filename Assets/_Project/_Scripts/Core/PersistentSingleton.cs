using UnityEngine;

/// <summary>
/// A generic singleton base class that persists across scene loads.
/// </summary>
/// <typeparam name="T">The type of the singleton instance.</typeparam>
public class PersistentSingleton<T> : MonoBehaviour where T : Component
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<T>();
                if (_instance == null)
                {
                    GameObject go = new GameObject(typeof(T).Name + " (Singleton)");
                    _instance = go.AddComponent<T>();
                }
            }
            return _instance;
        }
    }

    /// <summary>
    /// Make object persistent across scenes.
    /// Ensures only one instance exists.
    /// </summary>
    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            DontDestroyOnLoad(this.gameObject);
        }
        else if (_instance != this)
        {
            Debug.LogWarning($"Duplicate Singleton instance of type {typeof(T)} found. Destroying.");
            Destroy(gameObject);
        }
    }
    
    protected virtual void OnApplicationQuit()
    {
        _instance = null;
    }
    
    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}