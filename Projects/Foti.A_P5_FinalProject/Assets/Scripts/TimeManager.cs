using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeManager : MonoBehaviour
{
    // text object for the time
    public TMP_Text timeText;

    // variable for the amount of time before it hits midnight (restart time)
    public float startingMinutesBeforeMidnight = 120f;

    // amount of real world seconds that equals to 1 minute in-game
    public float realSecondsPerGameMinute = 3f;

    // time multiplier speed applied for every loop/reset
    public float speedIncreasePerLoop = 1.25f;

    // continues across scene reloads so the loop speeds up each attempt
    public static int loopCount = 1;

    // minutes remaining in game
    private float remainingGameMinutes;
    private bool isResetting = false;
    private bool loopPaused = false;

    void Start()
    {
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

        // visually resets the time back to 10:00
        timeText.text = $"{displayHour}:{displayMinute:00} PM";
    }

    public void TriggerMidnightReset()
    {
        // resets game and time
        if (isResetting) return;
        isResetting = true;

        loopCount++;

        // Reset any static player progress (like keys) before reloading
        PlayerKeys.ResetKeys();
        LockedUnlockedDoors.ResetDoorStates();

        // reloads scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // is called if the player escapes the museum before a reset can occur (or occur again)
    public void StopLoopOnEscape()
    {
        loopPaused = true;
    }
}
