using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public PlayerData Data;  // Doi tu private set thanh public de DebugPanel set duoc

    public event Action OnDataChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Data = PlayerData.Load();
    }

    public void NotifyDataChanged()
    {
        OnDataChanged?.Invoke();
    }

    public void SaveGame()
    {
        Data.Save();
        NotifyDataChanged();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) Data.Save();
    }

    private void OnApplicationQuit()
    {
        Data.Save();
    }
}