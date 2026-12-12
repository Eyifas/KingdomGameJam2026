using UnityEngine;
using UnityEngine.UI;

public class ReviveUI : MonoBehaviour
{
    public GameObject reviveCanvas;
    public Slider reviveSlider;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        reviveCanvas.SetActive(false);
    }

    private void LateUpdate()
    {
        bool showBar = playerHealth.IsReviving;

        reviveCanvas.SetActive(showBar);

        reviveSlider.value =
            playerHealth.ReviveProgress;
    }
}