using UnityEngine;
using TMPro;

public class EndSceneManager : MonoBehaviour
{
    public TMP_Text finalTimeText;
    public TMP_Text finalP1ScoreText;
    public TMP_Text finalP2ScoreText;

    private void Start()
    {
        int minutes = Mathf.FloorToInt(
            GameResults.survivalTime / 60
        );

        int seconds = Mathf.FloorToInt(
            GameResults.survivalTime % 60
        );

        finalTimeText.text = string.Format(
            "{0:00}:{1:00}", minutes, seconds
        );

        finalP1ScoreText.text =
            "Dead Skeletons: " + GameResults.player1Score;

        finalP2ScoreText.text =
            "Dead Skeletons: " + GameResults.player2Score;
    }
}
