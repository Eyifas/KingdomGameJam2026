using UnityEngine;

public class MagneticBondVisual : MonoBehaviour
{
    public MagneticBond magneticBond;

    public Color bondColor = new Color(0.7f, 0.4f, 1f);

    public float minWidth = 0.03f;
    public float maxWidth = 0.10f;

    public float waveAmount = 0.12f;
    public float waveSpeed = 20f;

    public int pointCount = 12;

    private LineRenderer line;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.enabled = false;
    }

    private void LateUpdate()
    {
        if (!magneticBond.isInRange ||
            magneticBond.isLocked ||
            magneticBond.IsSeparating)
        {
            line.enabled = false;
            return;
        }

        line.enabled = true;

        Vector3 start = magneticBond.player1.position;
        Vector3 end = magneticBond.player2.position;

        float distance = Vector2.Distance(start, end);

        float strength = Mathf.Clamp01(
            1f - distance / magneticBond.magneticRange
        );

        // Yaklaştıkça bağ kalınlaşır.
        float width = Mathf.Lerp(
            minWidth, maxWidth, strength
        );

        line.startWidth = width;
        line.endWidth = width;

        line.startColor = bondColor;
        line.endColor = bondColor;

        int count = Mathf.Max(2, pointCount);
        line.positionCount = count;

        Vector2 direction = ((Vector2)(end - start)).normalized;

        Vector3 perpendicular = new Vector3(
            -direction.y, direction.x, 0f
        );

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);

            Vector3 position = Vector3.Lerp(start, end, t);

            if (i != 0 && i != count - 1)
            {
                float wave = Mathf.Sin(
                    i * 4f + Time.time * waveSpeed
                );

                position += perpendicular *
                    wave * waveAmount;
            }

            line.SetPosition(i, position);
        }
    }
}
