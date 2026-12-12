using UnityEngine;
using TMPro;

public class FloatingHealText : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float lifeTime = 0.8f;

    private TMP_Text text;
    private Color originalColor;
    private float timer;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        originalColor = text.color;
    }

    public void Initialize(int amount)
    {
        text.text = "+" + amount + " HP";
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Yazıyı yukarı taşı.
        transform.position +=
            Vector3.up * moveSpeed * Time.deltaTime;

        // Yazıyı yavaşça şeffaflaştır.
        Color color = originalColor;

        color.a = originalColor.a *
            Mathf.Clamp01(1f - timer / lifeTime);

        text.color = color;

        // Süre dolunca yazıyı sil.
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
