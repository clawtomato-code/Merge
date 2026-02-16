
using Unity.VisualScripting;
using UnityEngine;
using System;
using System.Runtime.InteropServices;



public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header(" Settings ")]
    private GameState gameState;
    private ShapeState animalsShape;

    [Header(" Actions ")]
    public static Action<GameState> OnGameStateChanged;
    public static Action<GameMode> OnGameModeChanged;

    private const string SHAPE_KEY = "shape_index";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SetGameState(GameState.Menu);
    }



    public void SetGameState(GameState newGameState)
    {
        gameState = newGameState;
        OnGameStateChanged?.Invoke(gameState);
    }

    public GameState GetGameState()
    {
        return gameState;
    }

    public bool IsGameState()
    {
        return gameState == GameState.Game;
    }

    void OnApplicationPause(bool pause)
    {
        if (pause && gameState == GameState.Game)
        {
            // App is in background
            SetGameState(GameState.Pause);
            SaveGame();
        }
    }

    public void SaveGame()
    {
        GameSessionData gameSessionData = GameplayController.instance.GetSessionData();
        GameStateSaveController.instance.SaveGame(gameSessionData);
    }

    public void LoadGame()
    {
        GameSessionData loadedData = GameStateSaveController.instance.LoadGame();
        if (loadedData == null) return;
        GameplayController.instance.LoadSessionData(loadedData);
        ScoreManager.instance.LoadScoreData(loadedData.score);

        GameStateSaveController.instance.DeleteSave();
    }
    

    public ShapeState GetAnimalShape()
    {
        animalsShape = (ShapeState)PlayerPrefs.GetInt(SHAPE_KEY, 0);
        return animalsShape;
    }

    #region WebGL Bridge

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void RequestAchievementsFromWebsite();

    [DllImport("__Internal")]
    private static extern void RequestScoreFromWebsite();

    [DllImport("__Internal")]
    private static extern void PostScoreToWebsite(int score);
#endif

    public void GetAchievements()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        RequestAchievementsFromWebsite();
#endif
    }

    public void OnAchievementsReceived(string jsonData)
    {
        var data = JsonUtility.FromJson<AchievementsResponse>(jsonData);
        foreach (var a in data.achievements)
            Debug.Log($"{a.name}: {a.unlocked}");
    }

    public void GetScore()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        RequestScoreFromWebsite();
#endif
    }

    public void PostScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PostScoreToWebsite(score);
#endif
    }

    // Called by website via SendMessage
    public void OnScoreReceived(string jsonData)
    {
        var data = JsonUtility.FromJson<ScoreResponse>(jsonData);
        ScoreManager.instance.SetBestScoreFromWeb(data.bestScore);
    }

    // Called by website via SendMessage
    public void OnScorePosted(string jsonData)
    {
        var data = JsonUtility.FromJson<ScoreResponse>(jsonData);
        ScoreManager.instance.SetBestScoreFromWeb(data.bestScore);
    }

    #endregion
}

[System.Serializable]
public class Achievement
{
    public string id;
    public string name;
    public bool unlocked;
}

[System.Serializable]
public class AchievementsResponse
{
    public Achievement[] achievements;
}

[System.Serializable]
public class ScoreResponse
{
    public int bestScore;
}
