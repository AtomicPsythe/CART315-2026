using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Cart315.FirstPerson;

public class PaperNote : MonoBehaviour
{
    // the 4 digit electrical box settings (0 = first digit, 1 = second digit, 2 = third digit, 3 = fourth digit)
    [Range(0, 3)]
    public int digitIndex = 0;

    // digit code associated with each note
    public string digitValue = "4";

    // note contents
    public string noteContent = "";

    // audio
    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip exitSound;

    // UI for the paper notes
    public GameObject notePopupPanel;
    public TMP_Text noteBodyText;

    // player and input
    [SerializeField] private FPController player;

    private bool isReading = false;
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

        CodeProgress.foundDigits[digitIndex] = digitValue;

        if (notePopupPanel != null && noteBodyText != null)
        {
            if (audioSource != null && pickupSound != null)
                audioSource.PlayOneShot(pickupSound);

            // informs the player to press e again to close out of the note
            noteBodyText.text = noteContent + "\n\n[Press E to close]";
            notePopupPanel.SetActive(true);
            DisablePlayer(true);
            isReading = true;
            // prevents pressing e from immediately closing the note on the same frame
            toggleCooldown = 0.2f;
        }
    }

    void DisableNote()
    {
        if (audioSource != null && exitSound != null)
            audioSource.PlayOneShot(exitSound);

        if (notePopupPanel != null)
            notePopupPanel.SetActive(false);

        DisablePlayer(false);
        isReading = false;
        // prevents raycast interaction from immediately re-opening the note
        toggleCooldown = 0.2f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void DisablePlayer(bool disable)
    {
        if (player != null)
        {
            // disables player movement
            player.enabled = !disable;
        }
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

        // press e again to close out of the note
        if (pressedE)
        {
            DisableNote();
        }
    }
}

// tracks the progress of obatining the 4 digit code and resets the player's progress on it when the game resets
public static class CodeProgress
{
    public static string[] foundDigits = new string[] { "_", "_", "_", "_" };

    public static void ResetCode()
    {
        foundDigits = new string[] { "_", "_", "_", "_" };
    }

    public static string GetFullCode()
    {
        return string.Join("", foundDigits);
    }
}
