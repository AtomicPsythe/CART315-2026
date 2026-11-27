using UnityEngine;
using UnityEngine.InputSystem;

public class KeyPickup : MonoBehaviour
{
    // array for the rooms
    public enum KeyType { InventoryRoom, ElectricalRoom }

    // key for the inventory room
    public KeyType keyType = KeyType.InventoryRoom;

    private bool playerInRange = false;

    public void CollectKey()
    {
        if (keyType == KeyType.InventoryRoom)
            PlayerKeys.hasInventoryKey = true;
        else
            PlayerKeys.hasElectricalKey = true;

        // destroys keys once they are interacted with
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // if the player (with the Player tag) is within range, it will give the player the UI prompt to pick up the key
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}

    // checks whether the player has the keys on them or not
    public static class PlayerKeys
    {
        public static bool hasInventoryKey = false;
        public static bool hasElectricalKey = false;

        public static void ResetKeys()
        {
            hasInventoryKey = false;
            hasElectricalKey = false;
        }
    }
