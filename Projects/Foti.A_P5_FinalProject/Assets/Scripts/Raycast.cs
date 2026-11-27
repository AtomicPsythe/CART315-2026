using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Raycast : MonoBehaviour
{
    // raycast features
    [SerializeField] private float rayLength = 5f;
    private Camera _camera;

    private KeyPickup _keyPickup;

    // crosshair
    [SerializeField] private Image crosshair;

    // input key
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    void Start()
    {
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (Physics.Raycast(_camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f)), transform.forward, out RaycastHit hit, rayLength))
        {
            // if crosshair is on one of the keys, the crosshair turns red
            var keyItem = hit.collider.GetComponentInParent<KeyPickup>();
            if (keyItem != null)
            {
                _keyPickup = keyItem;
                HighlightCrosshair(true);
            }
            else
            {
                ClearKey();
            }
        }
        else
        {
            ClearKey();
        }

        if (_keyPickup != null)
        {
            bool pressedInteract = Input.GetKeyDown(interactKey) ||
                (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);

            if (pressedInteract)
            {
                _keyPickup.CollectKey();
                ClearKey();
            }
        }
    }

    void ClearKey()
    {
        if (_keyPickup != null)
        {
            HighlightCrosshair(false);
            _keyPickup = null;
        }
    }

    void HighlightCrosshair(bool on)
    {
        if (crosshair == null) return;
        crosshair.color = on ? Color.red : Color.white;
    }
}