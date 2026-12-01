using UnityEngine;

public class MenuMusicManager : MonoBehaviour
{
    public static MenuMusicManager Instance;

    private void Awake()
    {
        // prevents music overlap when going between menus
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // stops the main menu music so that the main game's music can play with no overlap
    public void StopMusic()
    {
        Instance = null;
        Destroy(gameObject);
    }
}
