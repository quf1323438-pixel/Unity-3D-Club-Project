using UnityEngine;

/// <summary>
/// Persistent singleton base class for MonoBehaviour managers.
/// Inherit as Singleton&lt;YourManager&gt;.
/// </summary>
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"Duplicate {typeof(T).Name} found. Destroying this GameObject.", this);
            Destroy(gameObject);
            return;
        }

        Instance = (T)this;

        // DontDestroyOnLoad only works on root GameObjects.
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
    }

    protected virtual void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
