using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MagneticBondVisual : MonoBehaviour
{
    public MagneticBond magneticBond;

    [Header("White Core")]
    public Color bondColor = Color.white;

    public float minWidth = 0.012f;
    public float maxWidth = 0.025f;
    public float coreWaveMultiplier = 0.35f;

    [Header("Purple Electricity")]
    public Color electricColor =
        new Color(0.65f, 0.25f, 1f, 0.9f);

    public float electricWidth = 0.06f;
    public float waveAmount = 0.15f;
    public float waveSpeed = 25f;

    public int pointCount = 40;

    private LineRenderer line;
    private LineRenderer electricLine;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.enabled = false;

        GameObject effect =
            new GameObject("PurpleElectricity");

        effect.transform.SetParent(transform, false);

        electricLine =
            effect.AddComponent<LineRenderer>();

        electricLine.sharedMaterial =
            line.sharedMaterial;

        electricLine.useWorldSpace = true;

        electricLine.sortingLayerID =
            line.sortingLayerID;

        electricLine.sortingOrder =
            line.sortingOrder - 1;

        electricLine.enabled = false;
    }

    private void LateUpdate()
    {
        if (magneticBond == null ||
            !magneticBond.isInRange ||
            magneticBond.isLocked ||
            magneticBond.IsSeparating)
        {
            line.enabled = false;
            electricLine.enabled = false;
            return;
        }

        line.enabled = true;
        electricLine.enabled = true;

        Vector3 start = magneticBond.player1.position;
        Vector3 end = magneticBond.player2.position;

        float distance = Vector2.Distance(start, end);

        float strength = Mathf.Clamp01(
            1f - distance / magneticBond.magneticRange
        );

        // BEYAZ ENERJİ ÇİZGİSİ

        float width = Mathf.Lerp(
            minWidth, maxWidth, strength
        );

        line.startWidth = width;
        line.endWidth = width;

        line.startColor = Color.white;
        line.endColor = Color.white;

        // MOR ELEKTRİK ÇİZGİSİ

        electricLine.startColor = electricColor;
        electricLine.endColor = electricColor;

        electricLine.startWidth = electricWidth;
        electricLine.endWidth = electricWidth;

        int count = Mathf.Max(2, pointCount);

        line.positionCount = count;
        electricLine.positionCount = count;

        Vector2 direction =
            ((Vector2)(end - start)).normalized;

        Vector3 perpendicular = new Vector3(
            -direction.y,
            direction.x,
            0f
        );

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);

            Vector3 position =
                Vector3.Lerp(start, end, t);

            float wave = Mathf.Sin(
                i * 2.5f + Time.time * waveSpeed
            );

            float envelope = Mathf.Sin(t * Mathf.PI);

            // Beyaz çizginin kıvrımları.
            Vector3 corePosition =
                position +
                perpendicular *
                wave *
                waveAmount *
                coreWaveMultiplier *
                envelope;

            // Mor çizginin kıvrımları.
            Vector3 electricPosition =
                position +
                perpendicular *
                wave *
                waveAmount *
                envelope;

            line.SetPosition(i, corePosition);

            electricLine.SetPosition(
                i, electricPosition
            );
        }
    }

    private void OnDisable()
    {
        if (line != null)
            line.enabled = false;

        if (electricLine != null)
            electricLine.enabled = false;
    }
}