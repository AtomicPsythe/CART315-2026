using UnityEngine;

public class LockedUnlockedDoors : MonoBehaviour
{
    public enum LockRequirement { InventoryKey, ElectricalKey, PowerRestored }

    // door(s) object(s)
    public MonoBehaviour[] targetDoors;

    // what unlocks this door
    public LockRequirement unlockCondition = LockRequirement.InventoryKey;

    // tracks whether museum power has been restored
    public static bool powerIsRestored = false;

    private bool isUnlocked = false;

    void Start()
    {
        // disables the ability for the player to freely open any door until unlocked
        foreach (var door in targetDoors)
        {
            if (door != null) door.enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isUnlocked) return;

        bool canUnlock = false;

        // possible unlock conditions
        if (unlockCondition == LockRequirement.InventoryKey)
            canUnlock = PlayerKeys.hasInventoryKey;
        else if (unlockCondition == LockRequirement.ElectricalKey)
            canUnlock = PlayerKeys.hasElectricalKey;
        else if (unlockCondition == LockRequirement.PowerRestored)
            canUnlock = powerIsRestored;

        if (canUnlock)
        {
            isUnlocked = true;

            // enables the door scripts so the doors open and close freely
            foreach (var door in targetDoors)
            {
                if (door != null) door.enabled = true;
            }
        }
    }

    // call this when the midnight loop resets so the exit doors lock again
    public static void ResetDoorStates()
    {
        powerIsRestored = false;
    }
}
