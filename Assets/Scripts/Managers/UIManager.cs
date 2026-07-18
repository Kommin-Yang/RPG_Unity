using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Windows Register")]
    [SerializeField] private List<UIWindow> availableWindows;

    private readonly Dictionary<Type, UIWindow> _windowsDictionary = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitWindows();
    }

    private void InitWindows()
    {
        foreach (var window in availableWindows)
        {
            _windowsDictionary[window.GetType()] = window;

            window.Close();
        }
    }

    public T GetWindow<T>() where T : UIWindow
    {
        if (_windowsDictionary.TryGetValue(typeof(T), out var window))
        {
            return window as T;
        }

        Debug.LogWarning($"window {typeof(T)} is not in the UIManager!");
        return null;
    }

    public void OpenWindow<T>() where T : UIWindow
    {
        var window = GetWindow<T>();
        window?.Open();
    }

    public void CloseWindow<T>() where T : UIWindow
    {
        var window = GetWindow<T>();
        window?.Close();
    }
}