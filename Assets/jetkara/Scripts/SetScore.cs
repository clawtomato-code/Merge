using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Playgama;
using Playgama.Modules.Storage;
using UnityEngine;

public class SetScore : MonoBehaviour
{
    public TextMesh bestScoreLabel;
    public TextMesh scoreLabel;

    private int localBestScore;

    private void Start()
    {
        Bridge.storage.IsAvailable(StorageType.PlatformInternal);
        Bridge.storage.IsSupported(StorageType.PlatformInternal);
        
        scoreLabel.text = CandyCoded.HapticFeedback.GameManager.score.ToString();

#if UNITY_WEBGL && !UNITY_EDITOR

        UpdateBestScoreFromWeb(JS_LoadProgress());
#else
        UpdateBestScoreFromWeb(0);
#endif


        if (CandyCoded.HapticFeedback.GameManager.score > 0 && CandyCoded.HapticFeedback.GameManager.score > localBestScore)
        {
            localBestScore = CandyCoded.HapticFeedback.GameManager.score;

#if UNITY_WEBGL && !UNITY_EDITOR
            JS_SaveProgress(localBestScore);
#endif
        }

        CandyCoded.HapticFeedback.GameManager.score = 0;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int JS_LoadProgress();
    [DllImport("__Internal")] private static extern void JS_SaveProgress(int record);
#endif
    
    public void UpdateBestScoreFromWeb(int score)
    {
        localBestScore = score;
        bestScoreLabel.text = score.ToString();
    }
}