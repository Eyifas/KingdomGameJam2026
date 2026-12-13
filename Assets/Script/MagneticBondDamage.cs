using UnityEngine;

[DefaultExecutionOrder(100)]
public class MagneticBondDamage : MonoBehaviour
{
    public float damageRadius = 0.12f;
    public float checkInterval = 0.05f;

    private MagneticBondVisual bondVisual;
    private LineRenderer line;

    private float nextCheckTime;

    private void Awake()
    {
        bondVisual = GetComponent<MagneticBondVisual>();
        line = GetComponent<LineRenderer>();
    }

    private void LateUpdate()
    {
        if (bondVisual == null || line == null)
            return;

        MagneticBond bond = bondVisual.magneticBond;

        if (bond == null ||
            !bond.isInRange ||
            bond.isLocked ||
            bond.IsSeparating ||
            !line.enabled)
            return;

        if (Time.time < nextCheckTime)
            return;

        nextCheckTime = Time.time + checkInterval;

        Vector2 start = bond.player1.position;
        Vector2 end = bond.player2.position;

        Vector2 direction = (end - start).normalized;
        float distance = Vector2.Distance(start, end);

        if (distance <= 0.5f)
            return;

        // Oyuncuların hemen çevresini hariç tut.
        start += direction * 0.25f;
        distance -= 0.5f;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            start,
            damageRadius,
            direction,
            distance
        );

        foreach (RaycastHit2D hit in hits)
        {
            EnemyDeath enemy =
                hit.collider.GetComponentInParent<EnemyDeath>();

            if (enemy == null)
                continue;

            float distance1 = Vector2.Distance(
                enemy.transform.position,
                bond.player1.position
            );

            float distance2 = Vector2.Distance(
                enemy.transform.position,
                bond.player2.position
            );

            int playerID =
                distance1 <= distance2 ? 1 : 2;

            enemy.Die(playerID);
        }
    }
}