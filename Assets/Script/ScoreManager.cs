using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TMP_Text timeText;
    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;

    public int player1Score;
    public int player2Score;

    public float survivalTime;

    private void Awake()
    {
        Instance = this;

        player1Score = 0;
        player2Score = 0;
        survivalTime = 0f;
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    private void Update()
    {
        survivalTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(survivalTime / 60);
        int seconds = Mathf.FloorToInt(survivalTime % 60);

        timeText.text = string.Format(
            "{0:00}:{1:00}", minutes, seconds
        );
    }

    public void AddKill(int playerID)
    {
        if (playerID == 1)
            player1Score++;

        else if (playerID == 2)
            player2Score++;

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        player1ScoreText.text = "Dead Skelton: " + player1Score.ToString();
        player2ScoreText.text = "Dead Skelton: " + player2Score.ToString();
    }
}
