using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameEnd : MonoBehaviour
{
    // scene restart and main menu variables
    [SerializeField] private string mainGameSceneName = "MainGame";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private GameObject playAgainButton;
    [SerializeField] private GameObject mainMenuButton;

    // fade to black variables
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeInDuration = 2.0f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    // ending text UI variables
    [SerializeField] private TMP_Text reportText;
    [SerializeField] private float typingSpeed = 0.035f;

    // ending audio variables
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typeBlipSound;
    [SerializeField] private float soundVolume = 0.5f;

    private bool isTransitioning = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // unlocks the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (reportText != null)
            reportText.text = "";

        // hides both buttons until the typewriter game end text is complete
        if (playAgainButton != null)
            playAgainButton.SetActive(false);

        if (mainMenuButton != null)
            mainMenuButton.SetActive(false);

        StartCoroutine(PlayEndingSequence());
    }

    private IEnumerator PlayEndingSequence()
    {
        // fades in from black to reveal game end message
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            fadePanel.raycastTarget = true;

            Color panelColor = fadePanel.color;
            panelColor.a = 1f;
            fadePanel.color = panelColor;

            float elapsed = 0f;
            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fadeInDuration);
                panelColor.a = 1f - Mathf.SmoothStep(0f, 1f, t);
                fadePanel.color = panelColor;
                yield return null;
            }

            panelColor.a = 0f;
            fadePanel.color = panelColor;
            fadePanel.raycastTarget = false;
        }

        // game end text
        string restoredTime = TimeManager.powerRestoredTime;
        int loopsExperienced = TimeManager.loopCount;

        string fullReport =
            "MUSEUM SECURITY TERMINAL — INCIDENT LOG #042\n" +
            "--------------------------------------------------\n" +
            "CURRENT TIME: 12:01 AM — TEMPORAL LOOP BROKEN\n\n" +
            $"STATUS: Main breaker grid restored at {restoredTime}.\n" +
            "EXIT DOORS: Emergency magnetic locks disengaged.\n" +
            $"LOOPS EXPERIENCED: {loopsExperienced}\n\n" +
            "SUMMARY: Night shift override verified. Anomaly contained.\n" +
            "Thank you for your service, Officer.";

        // typewriter effect
        if (reportText != null)
        {
            reportText.text = "";
            for (int i = 0; i < fullReport.Length; i++)
            {
                char c = fullReport[i];
                reportText.text += c;

                if (audioSource != null && typeBlipSound != null && !char.IsWhiteSpace(c))
                {
                    audioSource.PlayOneShot(typeBlipSound, soundVolume);
                }

                float delay = (c == '\n') ? typingSpeed * 6f : typingSpeed;
                yield return new WaitForSecondsRealtime(delay);
            }
        }

        // only shows both buttons once the text has finished being typed out
        yield return new WaitForSecondsRealtime(0.4f);

        if (playAgainButton != null)
            playAgainButton.SetActive(true);

        if (mainMenuButton != null)
            mainMenuButton.SetActive(true);
    }

    public void OnPlayAgainClicked()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        StartCoroutine(FadeOutAndLoadScene(mainGameSceneName));
    }

    // Hook your Main Menu button's OnClick() event to this
    public void OnMainMenuClicked()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        StartCoroutine(FadeOutAndLoadScene(mainMenuSceneName));
    }

    private IEnumerator FadeOutAndLoadScene(string targetSceneName)
    {
        if (fadePanel != null)
        {
            fadePanel.raycastTarget = true;
            Color panelColor = fadePanel.color;
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fadeOutDuration);
                panelColor.a = Mathf.SmoothStep(0f, 1f, t);
                fadePanel.color = panelColor;
                yield return null;
            }

            panelColor.a = 1f;
            fadePanel.color = panelColor;
        }

        // resets game progress back to 0
        Time.timeScale = 1f;
        TimeManager.loopCount = 0;
        TimeManager.powerRestoredTime = "11:58 PM";
        PlayerKeys.ResetKeys();
        CodeProgress.ResetCode();
        LockedUnlockedDoors.ResetDoorStates();

        SceneManager.LoadScene(targetSceneName);
    }
}