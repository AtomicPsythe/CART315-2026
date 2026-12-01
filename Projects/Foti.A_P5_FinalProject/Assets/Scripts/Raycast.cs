using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Raycast : MonoBehaviour
{
    // raycast features
    [SerializeField] private float rayLength = 5f;
    private Camera _camera;

    private KeyPickup _keyPickup;
    private ArtStands _artPlaque;
    private PaperNote _paperNote;
    private ElectricityPadlock _padlock;

    // outline
    private Outline _currentOutline;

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
            // if crosshair is on an interactable object, the crosshair turns red
            var keyItem = hit.collider.GetComponentInParent<KeyPickup>();
            var noteItem = hit.collider.GetComponentInParent<PaperNote>();
            var artStand = hit.collider.GetComponentInParent<ArtStands>();
            var padlockItem = hit.collider.GetComponentInParent<ElectricityPadlock>();

            if (keyItem != null)
            {
                SetSelection(keyItem.gameObject, keyItem, null, null, null);
            }
            else if (noteItem != null)
            {
                SetSelection(noteItem.gameObject, null, noteItem, null, null);
            }
            else if (artStand != null)
            {
                SetSelection(artStand.gameObject, null, null, artStand, null);
            }
            else if (padlockItem != null && padlockItem.interactable)
            {
                SetSelection(padlockItem.gameObject, null, null, null, padlockItem);
            }
            else
            {
                ClearSelection();
            }
        }
        else 
        {
            ClearSelection();
        }

        bool pressedInteract = Input.GetKeyDown(interactKey) ||
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);

        if (pressedInteract)
        {
            if (_keyPickup != null)
            {
                _keyPickup.CollectKey();
                ClearSelection();
            }
            else if (_paperNote != null)
            {
                _paperNote.Interact();
                ClearSelection();
            }
            else if (_artPlaque != null && !_artPlaque.IsReading)
            {
                _artPlaque.Interact();
                ClearSelection();
            }
            else if (_padlock != null)
            {
                _padlock.Interact();
                ClearSelection();
            }
        }
    } 

    // enables the quick outline component on the object that is hovered
    void SetSelection(GameObject targetObj, KeyPickup key, PaperNote note, ArtStands plaque, ElectricityPadlock padlock)
    {
        if (_keyPickup == key && _paperNote == note && _artPlaque == plaque && _padlock == padlock) return;

        ClearSelection();
        _keyPickup = key;
        _paperNote = note;
        _artPlaque = plaque;
        _padlock = padlock;

        _currentOutline = targetObj.GetComponentInChildren<Outline>();
        if (_currentOutline != null)
            _currentOutline.enabled = true;

        HighlightCrosshair(true);
    }

    // clears the red outline on the hovered objects
    void ClearSelection()
    {
        if (_currentOutline != null)
        {
            _currentOutline.enabled = false;
            _currentOutline = null;
        }

        _keyPickup = null;
        _paperNote = null;
        _artPlaque = null;
        _padlock = null;
        HighlightCrosshair(false);
    }

    void HighlightCrosshair(bool on)
    {
        if (crosshair == null) return;
        crosshair.color = on ? Color.red : Color.white;
    }
}
