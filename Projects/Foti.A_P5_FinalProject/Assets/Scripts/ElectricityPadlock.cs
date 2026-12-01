using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Cart315.FirstPerson;
using UnityEngine.Events;

public class ElectricityPadlock : MonoBehaviour
{
    // which padlock is being actively interacted with
    public static ElectricityPadlock ActivePadlock;

    public bool interactable = true;
    public GameObject LockCanvas;
    public GameObject wirePuzzleCanvas;
    public Text[] Text;

    // feedback on combination success or fail UI
    public Text statusText;
    public Color correctColor = Color.green;
    public Color incorrectColor = Color.red;

    // successful or incorrect electrical box response
    public bool isMainElectricityBox = false;
    public string wrongBoxMessage = "Incorrect electrical box for electricity, try another!";
    public Color wrongBoxColor = Color.black;

    // audio
    public AudioSource audioSource;
    public AudioClip interactSound;
    public AudioClip dialClickSound;
    public AudioClip incorrectSound;
    public AudioClip correctSound;

    // password settings variables
    public string Password;
    public string[] LockCharacterChoices;
    public int [] _lockCharacterNumber;
    public string _insertedPassword;

    // on unlock event
    public UnityEvent onUnlocked;

    [SerializeField] private FPController player;

    private bool isOpen = false;
    private float toggleCooldown = 0f;

    void Start()
    {
        if (LockCanvas != null)
            LockCanvas.SetActive(false);

        if (player == null)
            player = FindFirstObjectByType<FPController>();
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        _lockCharacterNumber = new int[Password.Length];
        UpdateUI();
    }

    void Update()
    {
        if (toggleCooldown > 0f)
        {
            toggleCooldown -= Time.unscaledDeltaTime;
            return;
        }

        if (!isOpen) return;

        // press e to enter lock view
        bool pressedE = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                        || Input.GetKeyDown(KeyCode.E);

        // press e again to exit lock view
        if (pressedE)
        {
            StopInteract();
        }
    } 

    public void ChangePassword(int number)
    {
        if (number < 0 || number >= _lockCharacterNumber.Length) return;

        _lockCharacterNumber[number]++;
        if (_lockCharacterNumber[number] >= LockCharacterChoices[number].Length)
        {
            _lockCharacterNumber[number] = 0;
        }

        // plays a click like sound whenever a padlock dial number changes
        if (audioSource != null && dialClickSound != null)
            audioSource.PlayOneShot(dialClickSound);
        
        // clears incorrect message when the player changes a digit
        if (statusText != null)
            statusText.text = "";

        UpdateUI();
    }

    public void CheckPassword()
    {
        int pass_len = Password.Length;
        _insertedPassword = "";
        for (int i = 0; i < pass_len; i++)
        {
            _insertedPassword += LockCharacterChoices[i][_lockCharacterNumber[i]].ToString();
        }

        if (Password == _insertedPassword)
        {
            Unlock();
        }
        else
        {
            ShowIncorrectFeedback();
        }
    }

    private void ShowIncorrectFeedback()
    {
        if (audioSource != null && incorrectSound != null)
            audioSource.PlayOneShot(incorrectSound);

        if (statusText != null)
        {
            statusText.text = "INCORRECT CODE";
            statusText.color = incorrectColor;
        }
    }

    public void Unlock()
    {
        if (audioSource != null && correctSound != null)
            audioSource.PlayOneShot(correctSound);

        interactable = false;
        onUnlocked.Invoke();
        StartCoroutine(UnlockSequence());
    }

    private IEnumerator UnlockSequence()
    {
        if (statusText != null)
        {
            statusText.text = isMainElectricityBox ? "CORRECT CODE" : wrongBoxMessage;
            statusText.color = isMainElectricityBox ? correctColor : wrongBoxColor;
        }

        // message stays on screen for 4 seconds before going away
        float waitTime = isMainElectricityBox ? 1f : 4f;
        yield return new WaitForSecondsRealtime(waitTime);

        StopInteract();

        if (isMainElectricityBox && wirePuzzleCanvas != null)
        {
            wirePuzzleCanvas.SetActive(true);
            DisablePlayer(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void UpdateUI()
    {
        int len = Text.Length;
        for ( int i=0;i<len;i++)
        {
            Text[i].text = LockCharacterChoices[i][_lockCharacterNumber[i]].ToString();
        }
    }

    // changes the password for the appropriate padlock being interacted with
    public void OnDialButtonClicked(int number)
    {
        if (ActivePadlock != null)
            ActivePadlock.ChangePassword(number);
    }

    // checks the password for the appropriate padlock being interacted with
    public void OnSubmitButtonClicked()
    {
        if (ActivePadlock != null)
            ActivePadlock.CheckPassword();
    }

    private void MouseDown()
    {
        Interact();
    }

    public void Interact()
    {
        if (!interactable || isOpen || toggleCooldown > 0f) return;

        if (LockCanvas != null)
            LockCanvas.SetActive(true);

        // plays sound when opening the padlock view
        if (audioSource != null && interactSound != null)
            audioSource.PlayOneShot(interactSound);

        DisablePlayer(true);
        isOpen = true;
        toggleCooldown = 0.2f;

        // shows and unlocks the cursor so that the player can change the numbers
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ActivePadlock = this;
    }

    public void StopInteract()
    {
        if (LockCanvas != null)
            LockCanvas.SetActive(false);

        DisablePlayer(false);
        isOpen = false;
        toggleCooldown = 0.2f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (ActivePadlock == this)
        ActivePadlock = null;
    }

    void DisablePlayer(bool disable)
    {
        if (player != null)
        {
            player.enabled = !disable;
        }
    }
}
