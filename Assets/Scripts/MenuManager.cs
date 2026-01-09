using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource clickSource;

    public void PlayGame()
    {
        if (clickSource) clickSource.Play();
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        if (clickSource) clickSource.Play();
        Application.Quit();
    }


    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (musicSource && !musicSource.isPlaying)
            musicSource.Play();
    }
}