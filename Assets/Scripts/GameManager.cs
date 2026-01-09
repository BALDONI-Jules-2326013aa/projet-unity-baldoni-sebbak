using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using BUT;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Text livesText;
    public Text scoreText;

    public int maxLives = 3;
    public Transform playerSpawnPoint;
    public float invincibilityDuration = 1.5f;

    public AudioSource deathSource;

    public AudioSource musicSource;
    public KeyCode toggleMusicKey = KeyCode.M;

    private int currentLives;
    private int score;
    private bool isInvincible;
    private bool hasTrophy;

    public int KeysCollected { get; private set; }
    public int Score => score;
    public bool HasTrophy => hasTrophy;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (Instance && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);



        currentLives = maxLives;
        UpdateLivesUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleMusicKey) && musicSource)
        {
            if (musicSource.isPlaying) musicSource.Pause();
            else musicSource.Play();
        }
    }

    public void PlayerDied(GameObject player, bool fromDeadZone = true)
    {
        if (isInvincible) return;

        currentLives--;
        UpdateLivesUI();

        if (deathSource)
        {
            deathSource.transform.position = player.transform.position;
            deathSource.Play();
        }

        if (currentLives <= 0)
        {
            stopMusic();

            SceneManager.LoadScene("GameOver");
            return;
        }

        if (fromDeadZone) RespawnPlayer(player);
        else StartCoroutine(RespawnRoutine(player));
    }

    private IEnumerator RespawnRoutine(GameObject player)
    {
        isInvincible = true;

        player.transform.position = playerSpawnPoint
            ? playerSpawnPoint.position
            : new Vector3(0, 2, 0);

        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    public void Collect(Collectible.CollectibleType type)
    {
        if (type == Collectible.CollectibleType.Coin)
        {
            score++;
            UpdateUI();
        }
        else if (type == Collectible.CollectibleType.Key)
        {
            KeysCollected++;
        }
        else if (type == Collectible.CollectibleType.Trophy)
        {
            hasTrophy = true;
        }
    }

    private void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score : " + score;
    }

    private void UpdateLivesUI()
    {
        if (!livesText) return;

        if (currentLives <= 0)
        {
            livesText.text = "GAME OVER";
            score = 0;
            return;
        }

        string hearts = "";
        for (int i = 0; i < currentLives; i++) hearts += "❤️";// virer lemoji si il bug!
        livesText.text = "Vies : " + hearts;
    }

    public void UseKey()
    {
        if (KeysCollected > 0) KeysCollected--;
    }

    private void RespawnPlayer(GameObject player)
    {
        isInvincible = true;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        player.transform.position = playerSpawnPoint
            ? playerSpawnPoint.position
            : new Vector3(0, 2, 0);

        if (cc) cc.enabled = true;

        StartCoroutine(InvincibilityCooldown());
    }

    private IEnumerator InvincibilityCooldown()
    {
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    public void stopMusic()
    {

        if (musicSource && musicSource.isPlaying)
            musicSource.Stop();
    }
}