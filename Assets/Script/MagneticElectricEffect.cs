using UnityEngine;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(LineRenderer))]
public class MagneticElectricEffect : MonoBehaviour
{
    public Color electricColor =
        new Color(0.65f, 0.25f, 1f, 0.9f);

    public float amplitude = 0.07f;
    public float frequency = 9f;
    public float speed = 25f;
    public float width = 0.035f;
    public int segments = 32;

    private LineRenderer mainLine;
    private LineRenderer electricLine;

    private void Start()
    {
        mainLine = GetComponent<LineRenderer>();

        GameObject effect = new GameObject("PurpleElectricity");
        effect.transform.SetParent(transform, false);

        electricLine = effect.AddComponent<LineRenderer>();

        electricLine.sharedMaterial = mainLine.sharedMaterial;
        electricLine.useWorldSpace = true;
        electricLine.sortingLayerID = mainLine.sortingLayerID;
        electricLine.sortingOrder = mainLine.sortingOrder - 1;
        electricLine.enabled = false;
    }

    private void LateUpdate()
    {
        if (electricLine == null)
            return;

            mainLine.startColor = Color.white;
mainLine.endColor = Color.white;

mainLine.startWidth = 0.025f;
mainLine.endWidth = 0.025f;

        electricLine.enabled =
            mainLine.enabled &&
            mainLine.positionCount >= 2;

        if (!electricLine.enabled)
            return;

        Vector3 start = mainLine.GetPosition(0);

        Vector3 end = mainLine.GetPosition(
            mainLine.positionCount - 1
        );

        if (!mainLine.useWorldSpace)
        {
            start = transform.TransformPoint(start);
            end = transform.TransformPoint(end);
        }

        Vector3 direction = (end - start).normalized;

        Vector3 perpendicular = new Vector3(
            -direction.y, direction.x, 0f
        );

        int count = Mathf.Max(2, segments);

        electricLine.positionCount = count;
        electricLine.startWidth = width;
        electricLine.endWidth = width;

        electricLine.startColor = electricColor;
        electricLine.endColor = electricColor;

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);

            float wave = Mathf.Sin(
                t * frequency * Mathf.PI * 2f
                + Time.time * speed
            );

            float offset = wave * amplitude *
                           Mathf.Sin(t * Mathf.PI);

            Vector3 position =
                Vector3.Lerp(start, end, t) +
                perpendicular * offset;

            electricLine.SetPosition(i, position);
        }
    }

    private void OnDisable()
    {
        if (electricLine != null)
            electricLine.enabled = false;
    }
}