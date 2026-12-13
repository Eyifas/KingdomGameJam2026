using UnityEngine;

public class TeleportState : MonoBehaviour
{
    public bool oneUseOnly = false;

    private bool hasTeleported = false;
    private float nextTeleportTime = 0f;

    public bool CanTeleport()
    {
        if (oneUseOnly && hasTeleported)
            return false;

        return Time.time >= nextTeleportTime;
    }

    public void RegisterTeleport(float cooldown)
    {
        hasTeleported = true;
        nextTeleportTime = Time.time + cooldown;
    }
}