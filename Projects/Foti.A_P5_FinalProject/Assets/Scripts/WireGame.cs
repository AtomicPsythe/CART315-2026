using UnityEngine;
using UnityEngine.EventSystems;
using Cart315.FirstPerson;

public class WireGame : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // wire parts
    public RectTransform wireEnd;
    public RectTransform matchingTarget;
    public RectTransform wireBase;
    public float snapDistance = 75f;

    // power and exit door references
    public LightManager lightManager;
    public MonoBehaviour[] frontExitDoors;
    public int totalWires = 4;

    // audio
    public AudioSource audioSource;
    public AudioClip openPuzzleSound;
    public AudioClip grabWireSound;
    public AudioClip connectWireSound;
    public AudioClip completePuzzleSound;

    // UI references and starting positions
    RectTransform rectTransform;
    Canvas parentCanvas;
    Vector3 startCapPosition;
    Vector3 anchorWorldPosition;
    Vector2 startWireSize;
    bool isConnected = false;
    bool initialized = false;

    // tracks how many wire pairs have been connected across all the wires
    static int connectedWiresCount = 0;

    void OnEnable()
    {
        // resets the wire counter whenever the wire puzzle opens
        connectedWiresCount = 0;
        isConnected = false;

        // plays the open wire game sound sound
        if (audioSource == null)
            audioSource = GetComponentInParent<AudioSource>();

        if (audioSource != null && openPuzzleSound != null)
            audioSource.PlayOneShot(openPuzzleSound);
    }

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponentInParent<AudioSource>();

        // sets up wire anchors and starting dimensions
        InitializeWire();

        // ensures the front exit doors stay locked until power is restored
        if (frontExitDoors != null)
        {
            foreach (var door in frontExitDoors)
            {
                if (door != null) door.enabled = false;
            }
        }
    }

    // retains starting positions and adjusts the wire bar pivot so it stretches outward from the left socket (prevents it from looking weird)
    void InitializeWire()
    {
        if (initialized) return;
        initialized = true;

        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
        startCapPosition = rectTransform.position;

        if (wireEnd != null)
        {
            startWireSize = wireEnd.sizeDelta;

            // shifts the pivot to the left center edge without visually moving the wire bar
            Vector2 oldPivot = wireEnd.pivot;
            Vector2 newPivot = new Vector2(0f, 0.5f);
            Vector2 deltaPivot = newPivot - oldPivot;
            Vector3 deltaPos = new Vector3(
                deltaPivot.x * wireEnd.rect.width * wireEnd.lossyScale.x,
                deltaPivot.y * wireEnd.rect.height * wireEnd.lossyScale.y,
                0f
            );
            wireEnd.pivot = newPivot;
            wireEnd.position += deltaPos;

            // pins the base of the wire to the left socket
            anchorWorldPosition = wireBase != null ? wireBase.position : wireEnd.position;
        }
        else
        {
            anchorWorldPosition = startCapPosition;
        }
    }

    // runs when the player first clicks and starts dragging a wire cap
    public void OnBeginDrag(PointerEventData eventData)
    {
        // plays sound when grabbing a wire
        if (audioSource != null && grabWireSound != null)
            audioSource.PlayOneShot(grabWireSound);

        InitializeWire();
        if (isConnected) return;
        UpdateWire(eventData.position);
    }

    // continuously stretches and rotates the wire toward the cursor while dragging
    public void OnDrag(PointerEventData eventData)
    {
        if (isConnected) return;
        UpdateWire(eventData.position);
    }

    // checks if the wire was dropped close enough to its matching color on the other side
    public void OnEndDrag(PointerEventData eventData)
    {
        if (isConnected || matchingTarget == null) return;

        // converts the matching wire's position into coordinates to compare with the mouse drop
        Camera uiCam = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? parentCanvas.worldCamera : null;

        Vector2 targetScreenPos = RectTransformUtility.WorldToScreenPoint(uiCam, matchingTarget.position);
        float dist = Vector2.Distance(eventData.position, targetScreenPos);

        // snaps the wire into place if released within snap distance of the matching color
        if (dist <= snapDistance)
        {
            UpdateWire(targetScreenPos);
            matchingTarget.GetComponent<WireGame>()?.Done();
            Done();
            return;
        }

        // resets the wire cap and bar back to their starting positions if dropped on the wrong spot
        rectTransform.position = startCapPosition;
        rectTransform.rotation = Quaternion.identity;

        if (wireEnd != null)
        {
            wireEnd.position = anchorWorldPosition;
            wireEnd.rotation = Quaternion.identity;
            wireEnd.sizeDelta = startWireSize;
        }
    }

    // marks this wire pair as connected and checks if all 4 wires are finished
    public void Done()
    {
        if (isConnected) return;
        isConnected = true;

        // only increments the total count for the 4 draggable left wires
        if (matchingTarget != null)
        {
            // plays connecting sound when a wire connects to its matching color
            if (audioSource != null && connectWireSound != null)
                audioSource.PlayOneShot(connectWireSound);

            connectedWiresCount++;

            if (connectedWiresCount >= totalWires)
            {
                CompletePuzzleAndRestorePower();
            }
        }
    }

    void CompletePuzzleAndRestorePower()
    {
        // plays power restoration sound in world space so that it doesn't cut off when the mini game closes
        if (completePuzzleSound != null)
        {
            Vector3 soundPos = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(completePuzzleSound, soundPos);
        }

        // unfreezes player and locks the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        var player = FindFirstObjectByType<FPController>();
        if (player != null)
            player.enabled = true;

        // restores power
        LightManager lm = lightManager != null ? lightManager : FindFirstObjectByType<LightManager>();
        if (lm != null)
            lm.RestorePower();
            LockedUnlockedDoors.powerIsRestored = true;

        // unlocks the exit doors
        if (frontExitDoors != null)
        {
            foreach (var door in frontExitDoors)
            {
                if (door != null) door.enabled = true;
            }
        }

        // closes the wire game UI once the game is completed
        if (parentCanvas != null)
            parentCanvas.gameObject.SetActive(false);
    }

    // moves the draggable cap, rotates the wire toward the target, and stretches its width
    void UpdateWire(Vector2 targetScreenPos)
    {
        if (wireEnd == null) return;

        // translates the mouse position into UI world coordinates
        Camera uiCam = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? parentCanvas.worldCamera : null;

        Vector3 newPosition;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            rectTransform,
            targetScreenPos,
            uiCam,
            out newPosition
        );

        // positions the cap at the cursor and keeps the wire bar anchored to the left socket
        rectTransform.position = newPosition;
        wireEnd.position = anchorWorldPosition;
        Vector3 direction = newPosition - anchorWorldPosition;

        // rotates both the wire bar and cap to point cleanly toward the cursor
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion aimRotation = Quaternion.FromToRotation(Vector3.right, direction.normalized);
            wireEnd.rotation = aimRotation;
            rectTransform.rotation = aimRotation;
        }

        // stretches the wire bar's width to bridge the exact distance between socket and cap
        float scaleFactor = parentCanvas != null ? parentCanvas.scaleFactor : 1f;
        float dist = Vector2.Distance(anchorWorldPosition, newPosition) / scaleFactor;
        wireEnd.sizeDelta = new Vector2(dist, startWireSize.y);
    }
}
