using UnityEngine;

public class BondBurstEffect : MonoBehaviour
{
    public MagneticBond magneticBond;

    public ParticleSystem bondBurst;
    public ParticleSystem separationBurst;

    private bool wasLocked;
    private bool wasSeparating;

    private void LateUpdate()
    {
        Vector3 center =
            (magneticBond.player1.position +
             magneticBond.player2.position) / 2f;

        // Birleşme efekti
        if (magneticBond.isLocked && !wasLocked)
        {
            bondBurst.transform.position = center;
            bondBurst.Play();
        }

        // Ayrılma efekti
        if (magneticBond.IsSeparating && !wasSeparating)
        {
            separationBurst.transform.position = center;
            separationBurst.Play();
        }

        wasLocked = magneticBond.isLocked;
        wasSeparating = magneticBond.IsSeparating;
    }
}