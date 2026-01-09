using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameMenu : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource clickSource;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (musicSource && !musicSource.isPlaying)
            musicSource.Play();
    }

    public void BackToMenu()
    {
        if (clickSource) clickSource.Play();
        SceneManager.LoadScene("MainMenu");
    }
}