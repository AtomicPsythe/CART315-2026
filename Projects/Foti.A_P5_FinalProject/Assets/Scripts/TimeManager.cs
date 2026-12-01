using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeManager : MonoBehaviour
{
    // text object for the time
    public TMP_Text timeText;

    // audio
    public AudioSource audioSource;
    public AudioClip timeTickSound;
    public AudioClip warningResetSound;
    public AudioClip resetSound;

    // how many in-game minutes beforethe warning sound plays
    public float warningMinutesBeforeMidnight = 5f;

    // variable for the amount of time before it hits midnight (restart time)
    public float startingMinutesBeforeMidnight = 120f;

    // amount of real world seconds that equals to 1 minute in-game
    public float realSecondsPerGameMinute = 3f;

    // time multiplier speed applied for every loop/reset
    public float speedIncreasePerLoop = 1.25f;

    // continues across scene reloads so the loop speeds up each attempt
    public static int loopCount = 1;

    // records the time when the power was restored by the player
    public static string powerRestoredTime = "11:58 PM";

    // minutes remaining in game
    private float remainingGameMinutes;
    private int lastDisplayedMinute = -1;
    private bool warningPlayed = false;
    private bool isResetting = false;
    private bool loopPaused = false;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        remainingGameMinutes = startingMinutesBeforeMidnight;
        UpdateTimeDisplay();
    }

    void Update()
    {
        if (isResetting || loopPaused) return;

        // calculates the current active speed multiplier for the time based on how many loops have happened
        float currentSpeedMultiplier = Mathf.Pow(speedIncreasePerLoop, loopCount - 1);
        float gameMinutesPassed = (Time.deltaTime / realSecondsPerGameMinute) * currentSpeedMultiplier;

        remainingGameMinutes -= gameMinutesPassed;

        // plays reset warning sound once when approaching 12:00
        if (!warningPlayed && remainingGameMinutes <= warningMinutesBeforeMidnight && remainingGameMinutes > 0f)
        {
            warningPlayed = true;
            if (audioSource != null && warningResetSound != null)
                audioSource.PlayOneShot(warningResetSound);
        }

        // if the time is anywhere before 12:00 then it counts down, otherwise it calls the function to reset the game
        if (remainingGameMinutes <= 0f)
        {
            remainingGameMinutes = 0f;
            UpdateTimeDisplay();
            TriggerMidnightReset();
        }
        else
        {
            UpdateTimeDisplay();
        }
    }

    void UpdateTimeDisplay()
    {
        if (timeText == null) return;

        // displays the time and counts down from 10:00
        if (remainingGameMinutes <= 0f)
        {
            timeText.text = $"12:00 AM";
            return;
        }

        // minutes and hours tick down over time in relation to the real world seconds and game minutes
        int elapsedMinutes = Mathf.FloorToInt(startingMinutesBeforeMidnight - remainingGameMinutes);
        int displayHour = 10 + (elapsedMinutes / 60);
        int displayMinute = elapsedMinutes % 60;

        // plays the time ticking sound for every minute passed
        if (elapsedMinutes != lastDisplayedMinute)
        {
            if (lastDisplayedMinute != -1 && audioSource != null && timeTickSound != null)
            {
                audioSource.PlayOneShot(timeTickSound);
            }
            lastDisplayedMinute = elapsedMinutes;
        }

        // visually resets the time back to 10:00
        //timeText.text = $"{displayHour}:{displayMinute:00} PM";
        string formattedTime = $"{displayHour}:{displayMinute:00} PM";
        timeText.text = formattedTime;

        if (!loopPaused)
            powerRestoredTime = formattedTime;
    }

    public void TriggerMidnightReset()
    {
        // resets game and time
        if (isResetting) return;
        isResetting = true;

        // plays reset sound across the scene reload so it isn't cut off
        PlayPersistentSound(resetSound);

        loopCount++;

        // Reset any static player progress (like keys) before reloading
        PlayerKeys.ResetKeys();
        CodeProgress.ResetCode();
        LockedUnlockedDoors.ResetDoorStates();

        // reloads scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // creates a temporary audio source that plays as the scene is resetting/reloading to ensure the sound finishes and doesn't get cut off
    void PlayPersistentSound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject tempAudio = new GameObject("ResetAudio");
        DontDestroyOnLoad(tempAudio);

        AudioSource source = tempAudio.AddComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = 0f;
        source.Play();

        Destroy(tempAudio, clip.length + 0.1f);
    }

    // is called if the player escapes the museum before a reset can occur (or occur again)
    public void StopLoopOnEscape()
    {
        loopPaused = true;
    }
}
