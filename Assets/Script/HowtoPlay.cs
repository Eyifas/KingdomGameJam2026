using UnityEngine;

public class HowToPlay : MonoBehaviour
{
    public GameObject howToPlayPanel;

    private static bool hasSeenTutorial = false;

    private void Start()
    {
        if (!hasSeenTutorial)
        {
            howToPlayPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            howToPlayPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void StartGame()
    {
        hasSeenTutorial = true;

        howToPlayPanel.SetActive(false);

        Time.timeScale = 1f;
    }
}