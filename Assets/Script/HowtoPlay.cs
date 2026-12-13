using UnityEngine;

public class HowToPlay : MonoBehaviour
{
    public GameObject howToPlayPanel;

    private void Start()
    {
        howToPlayPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        howToPlayPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}