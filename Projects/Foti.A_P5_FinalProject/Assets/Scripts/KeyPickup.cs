using UnityEngine;
using UnityEngine.InputSystem;

public class KeyPickup : MonoBehaviour
{
    // array for the rooms
    public enum KeyType { InventoryRoom, ElectricalRoom }

    // key for the inventory room
    public KeyType keyType = KeyType.InventoryRoom;

    // sound effect played on pickup
    public AudioClip pickupSound;

    private bool playerInRange = false;

    public void CollectKey()
    {
        if (keyType == KeyType.InventoryRoom)
            PlayerKeys.hasInventoryKey = true;
        else
            PlayerKeys.hasElectricalKey = true;

        // key sound pickup
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        // destroys keys once they are interacted with
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // if the player is within range, it will give the player the red outliine signaling that they can pick it up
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
