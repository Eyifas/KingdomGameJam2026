using UnityEngine;
using TMPro;

public class HighScore : MonoBehaviour
{
    public TMP_Text highScoreText;

    private void Start()
    {
        int bestP1 = PlayerPrefs.GetInt("BestP1", 0);
        int bestP2 = PlayerPrefs.GetInt("BestP2", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        bestP1 = Mathf.Max(bestP1, GameResults.player1Score);
        bestP2 = Mathf.Max(bestP2, GameResults.player2Score);
        bestTime = Mathf.Max(bestTime, GameResults.survivalTime);

        PlayerPrefs.SetInt("BestP1", bestP1);
        PlayerPrefs.SetInt("BestP2", bestP2);
        PlayerPrefs.SetFloat("BestTime", bestTime);

        PlayerPrefs.Save();

        int minutes = Mathf.FloorToInt(bestTime / 60f);
        int seconds = Mathf.FloorToInt(bestTime % 60f);

        if (highScoreText != null)
        {
            highScoreText.text =

                "High Score " +
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }
    }
}