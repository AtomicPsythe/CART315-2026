using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Cart315.FirstPerson;

public class ArtStands : MonoBehaviour
{
    // art stand text
    public string plaqueText = "EXHIBIT #01 — 'THE WATCHER'\n\nBehind the glass, all entrances are seen.\nWhere guests first greet the night, the brass keys gleam.";

    // ui and audio
    public GameObject notePopupPanel;
    public TMP_Text noteBodyText;
    public AudioSource audioSource;
    public AudioClip readSound;
    public AudioClip closeSound;

    [SerializeField] private FPController player;

    private bool isReading = false;
    public bool IsReading => isReading;
    private float toggleCooldown = 0f;

    void Start()
    {
        if (notePopupPanel != null)
            notePopupPanel.SetActive(false);

        if (player == null)
            player = FindFirstObjectByType<FPController>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        if (isReading || toggleCooldown > 0f) return;

        if (notePopupPanel != null && noteBodyText != null)
        {
            if (audioSource != null && readSound != null)
                audioSource.PlayOneShot(readSound);

            noteBodyText.text = plaqueText + "\n\n[Press E to close]";
            notePopupPanel.SetActive(true);
            DisablePlayer(true);
            isReading = true;
            toggleCooldown = 0.2f;
        }
    }

    void ClosePlaque()
    {
        if (audioSource != null && closeSound != null)
            audioSource.PlayOneShot(closeSound);

        if (notePopupPanel != null)
            notePopupPanel.SetActive(false);

        DisablePlayer(false);
        isReading = false;
        toggleCooldown = 0.2f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void DisablePlayer(bool disable)
    {
        if (player != null)
            player.enabled = !disable;
    }

    private void Update()
    {
        if (toggleCooldown > 0f)
        {
            toggleCooldown -= Time.unscaledDeltaTime;
            return;
        }

        if (!isReading) return;

        bool pressedE = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                        || Input.GetKeyDown(KeyCode.E);

        if (pressedE)
        {
            ClosePlaque();
        }
    }
}
