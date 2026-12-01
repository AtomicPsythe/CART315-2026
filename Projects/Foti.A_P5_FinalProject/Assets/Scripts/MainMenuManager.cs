using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        if (MenuMusicManager.Instance != null)
        {
            MenuMusicManager.Instance.StopMusic();
        }

        SceneManager.LoadScene("Context");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void Controls()
    {
        SceneManager.LoadScene("Controls");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void BackButton()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
