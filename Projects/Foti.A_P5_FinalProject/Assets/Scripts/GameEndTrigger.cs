using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Cart315.FirstPerson;

public class GameEndTrigger : MonoBehaviour
{
    // scene and fade settings
    [SerializeField] private string endSceneName = "GameEnd";
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeOutDuration = 2.0f;

    // power needs to be restored in order to trigger the game end
    [SerializeField] private bool requirePowerRestored = true;

    private bool isFading = false;

    private void Start()
    {
        // ensures the fade is not visible until it is triggered when exiting the museum
        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            c.a = 0f;
            fadePanel.color = c;
            fadePanel.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isFading || !other.CompareTag("Player")) return;

        // only triggers the game end if the power is restored and the player exits the museum and interacts with the exit area collider
        if (requirePowerRestored && !LockedUnlockedDoors.powerIsRestored) return;

        isFading = true;

        // stops the time and disables the player so that the two aren't fuctional as the game is ending
        TimeManager tm = FindFirstObjectByType<TimeManager>();
        if (tm != null) tm.StopLoopOnEscape();

        FPController player = other.GetComponentInParent<FPController>();
        if (player != null) player.enabled = false;

        StartCoroutine(FadeOutAndLoad());
    }

    private IEnumerator FadeOutAndLoad()
    {
        // the fade out itself
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            Color panelColor = fadePanel.color;
            panelColor.a = 0f;
            fadePanel.color = panelColor;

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

        SceneManager.LoadScene(endSceneName);
    }
}
