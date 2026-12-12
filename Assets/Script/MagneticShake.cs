using UnityEngine;

public class MagneticShake : MonoBehaviour
{
    public MagneticBond magneticBond;

    public Transform player1Visual;
    public Transform player2Visual;

    public float shakeAmount = 0.035f;
    public float shakeSpeed = 45f;

    private Vector3 originalPosition1;
    private Vector3 originalPosition2;

    private void Start()
    {
        originalPosition1 = player1Visual.localPosition;
        originalPosition2 = player2Visual.localPosition;
    }

    private void LateUpdate()
    {
        if (magneticBond.isLocked)
        {
            float x = Mathf.Sin(Time.time * shakeSpeed)
                * shakeAmount;

            float y = Mathf.Cos(Time.time * shakeSpeed)
                * shakeAmount;

            Vector3 shake = new Vector3(x, y, 0f);

            player1Visual.localPosition =
                originalPosition1 + shake;

            player2Visual.localPosition =
                originalPosition2 - shake;
        }
        else
        {
            player1Visual.localPosition = originalPosition1;
            player2Visual.localPosition = originalPosition2;
        }
    }
}
