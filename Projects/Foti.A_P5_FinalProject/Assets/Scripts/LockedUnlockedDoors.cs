using UnityEngine;

public class LockedUnlockedDoors : MonoBehaviour
{
    // door(s) object(s)
    public MonoBehaviour[] targetDoors;

    // key for door
    public KeyPickup.KeyType requiredKey = KeyPickup.KeyType.InventoryRoom;

    private bool isUnlocked = false;
    private Collider doorTrigger;

    void Start()
    {
        // disables the ability for the player to freely open any door (locks inventory and electrical room doors)
        foreach (var door in targetDoors)
        {
            if (door != null) door.enabled = false;
        }
    }

        void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isUnlocked) return;

        // checks if the player has the keys for each room
        bool hasKey = (requiredKey == KeyPickup.KeyType.InventoryRoom)
            ? PlayerKeys.hasInventoryKey
            : PlayerKeys.hasElectricalKey;

        if (hasKey)
        {
            isUnlocked = true;

            // refreshes the door's trigger radius so that the door's open script can come into effect
            foreach (var door in targetDoors)
            {
                if (door != null) door.enabled = true;
            }
        }        
    }
}
