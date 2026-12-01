using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Context : MonoBehaviour
{
    // scene and button variables
    [SerializeField] private string mainGameSceneName = "MainGame";
    [SerializeField] private GameObject startButton;

    // fade in
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    // context text
    [SerializeField] private TMP_Text contextText;
    [TextArea(6, 15)]
    [SerializeField] private string introBriefing =
        "MUSEUM NIGHT SHIFT — BRIEFING LOG\n" +
        "--------------------------------------------------\n" +
        "TIME: 10:00 PM\n\n" +
        "A sudden grid blackout has sealed the museum's exit doors.\n" +
        "Something is wrong with the clock—if you don't restore main power before 12:00 AM, the night resets.\n\n" +
        "1. Search for the staff keys.\n" +
        "2. Recover the 4-digit override code from the inventory.\n" +
        "3. Reconnect the basement breaker wires in the electrical room and escape.";
    [SerializeField] private float typingSpeed = 0.035f;

    // audio
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typeBlipSound;
    [SerializeField] private float soundVolume = 0.5f;

    private bool isStarting = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (contextText != null)
            contextText.text = "";

        // hides the start button until the text is written
        if (startButton != null)
            startButton.SetActive(false);

        StartCoroutine(PlayContextSequence());
    }

    private IEnumerator PlayContextSequence()
    {
        // fade in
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

        // typewriter effect
        if (contextText != null)
        {
            contextText.text = "";
            for (int i = 0; i < introBriefing.Length; i++)
            {
                char c = introBriefing[i];
                contextText.text += c;

                if (audioSource != null && typeBlipSound != null && !char.IsWhiteSpace(c))
                {
                    audioSource.PlayOneShot(typeBlipSound, soundVolume);
                }

                float delay = (c == '\n') ? typingSpeed * 6f : typingSpeed;
                yield return new WaitForSecondsRealtime(delay);
            }
        }

        // reveals start button once the text is finished writing
        yield return new WaitForSecondsRealtime(0.3f);
        if (startButton != null)
            startButton.SetActive(true);
    }

    public void OnStartShiftClicked()
    {
        if (isStarting) return;
        isStarting = true;
        StartCoroutine(FadeOutAndLoadGame());
    }

    private IEnumerator FadeOutAndLoadGame()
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
    }
}
