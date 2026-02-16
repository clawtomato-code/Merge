using UnityEngine;

public class SetScore : MonoBehaviour
{
    public TextMesh bestScoreLabel;
    public TextMesh scoreLabel;

    private int localBestScore;

    private void Start()
    {
        Debug.Log($"[SetScore] Start, current score: {CandyCoded.HapticFeedback.GameManager.score}");
        scoreLabel.text = CandyCoded.HapticFeedback.GameManager.score.ToString();

        // Request best score from website via bridge
        CandyCoded.HapticFeedback.GameManager.Instance.GetScore();

        int currentScore = CandyCoded.HapticFeedback.GameManager.score;
        if (currentScore > 0)
        {
            Debug.Log($"[SetScore] Posting score to web: {currentScore}");
            CandyCoded.HapticFeedback.GameManager.Instance.PostScore(currentScore);

            if (currentScore > localBestScore)
            {
                localBestScore = currentScore;
                Debug.Log($"[SetScore] New best score: {localBestScore}");
                bestScoreLabel.text = localBestScore.ToString();
            }
        }

        CandyCoded.HapticFeedback.GameManager.score = 0;
    }

    public void UpdateBestScoreFromWeb(int score)
    {
        Debug.Log($"[SetScore] UpdateBestScoreFromWeb: {score}");
        localBestScore = score;
        bestScoreLabel.text = score.ToString();
    }
}