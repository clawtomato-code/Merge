using UnityEngine;
using System.Runtime.InteropServices;

namespace CandyCoded.HapticFeedback
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameObject objects;

        public TextMesh scoreLabel;
        public static int score;

        public int Score
        {
            set
            {
                score = value;

                scoreLabel.text = Score.ToString();
            }
            get { return score; }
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
            Debug.Log("[WebBridge] GetAchievements -> requesting from website");
#if UNITY_WEBGL && !UNITY_EDITOR
            RequestAchievementsFromWebsite();
#endif
        }

        // Called by website via SendMessage
        public void OnAchievementsReceived(string jsonData)
        {
            Debug.Log($"[WebBridge] OnAchievementsReceived <- {jsonData}");
            var data = JsonUtility.FromJson<AchievementsResponse>(jsonData);
            foreach (var a in data.achievements)
                Debug.Log($"[WebBridge] Achievement: {a.id} - {a.name}: {a.unlocked}");
        }

        public void GetScore()
        {
            Debug.Log("[WebBridge] GetScore -> requesting from website");
#if UNITY_WEBGL && !UNITY_EDITOR
            RequestScoreFromWebsite();
#endif
        }

        public void PostScore(int bestScore)
        {
            Debug.Log($"[WebBridge] PostScore -> sending to website: {bestScore}");
#if UNITY_WEBGL && !UNITY_EDITOR
            PostScoreToWebsite(bestScore);
#endif
        }

        // Called by website via SendMessage
        public void OnScoreReceived(string jsonData)
        {
            Debug.Log($"[WebBridge] OnScoreReceived <- {jsonData}");
            var data = JsonUtility.FromJson<ScoreResponse>(jsonData);
            Debug.Log($"[WebBridge] Best score from web: {data.bestScore}");
            if (data.bestScore > 0)
            {
                var setScore = FindObjectOfType<SetScore>();
                if (setScore != null)
                    setScore.UpdateBestScoreFromWeb(data.bestScore);
            }
        }

        // Called by website via SendMessage
        public void OnScorePosted(string jsonData)
        {
            Debug.Log($"[WebBridge] OnScorePosted <- {jsonData}");
            var data = JsonUtility.FromJson<ScoreResponse>(jsonData);
            Debug.Log($"[WebBridge] Score posted confirmed, best: {data.bestScore}");
        }

        #endregion

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            score = 0;

            InvokeRepeating("CreateObjects", 1, 2);
        }

        void CreateObjects()
        {
            Instantiate(objects, new Vector3(7.5f, Random.Range(-2f, 2.1f), 0), Quaternion.identity);
        }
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
}