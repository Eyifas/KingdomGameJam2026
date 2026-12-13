using UnityEngine;

public class MagneticShake : MonoBehaviour
{
    public MagneticBond magneticBond;

    public Transform player1Visual;
    public Transform player2Visual;

    [Header("Magnetic Shake")]
    public float shakeAmount = 0.035f;
    public float shakeSpeed = 45f;

    [Header("Hit Shake")]
    public float hitShakeAmount = 0.05f;
    public float hitShakeDuration = 0.12f;
    public float hitShakeSpeed = 90f;

    private Vector3 originalPosition1;
    private Vector3 originalPosition2;

    private float hitEndTime1;
    private float hitEndTime2;

    private void Start()
    {
        originalPosition1 = player1Visual.localPosition;
        originalPosition2 = player2Visual.localPosition;
    }

    public void PlayHitShake(Transform playerVisual)
    {
        if (playerVisual == player1Visual)
        {
            hitEndTime1 = Time.time + hitShakeDuration;
        }
        else if (playerVisual == player2Visual)
        {
            hitEndTime2 = Time.time + hitShakeDuration;
        }
    }

    private void LateUpdate()
    {
        Vector3 magneticOffset = Vector3.zero;

        // Mevcut manyetik sarsıntı.
        if (magneticBond.isLocked)
        {
            float x = Mathf.Sin(Time.time * shakeSpeed)
                * shakeAmount;

            float y = Mathf.Cos(Time.time * shakeSpeed)
                * shakeAmount;

            magneticOffset = new Vector3(x, y, 0f);
        }

        // Hasar sarsıntıları.
        Vector3 hitOffset1 = GetHitOffset(hitEndTime1);
        Vector3 hitOffset2 = GetHitOffset(hitEndTime2);

        // İki efekti birleştir.
        player1Visual.localPosition =
            player1Visual.gameObject.activeInHierarchy
            ? originalPosition1 + magneticOffset + hitOffset1
            : originalPosition1;

        player2Visual.localPosition =
            player2Visual.gameObject.activeInHierarchy
            ? originalPosition2 - magneticOffset + hitOffset2
            : originalPosition2;
    }

    private Vector3 GetHitOffset(float endTime)
    {
        float remainingTime = endTime - Time.time;

        if (remainingTime <= 0f)
            return Vector3.zero;

        float intensity = Mathf.Clamp01(
            remainingTime / hitShakeDuration
        );

        float elapsedTime =
            hitShakeDuration - remainingTime;

        float x = Mathf.Cos(elapsedTime * hitShakeSpeed)
            * hitShakeAmount * intensity;

        return new Vector3(x, 0f, 0f);
    }
}