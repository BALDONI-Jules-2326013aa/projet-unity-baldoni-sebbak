using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class ExtractionZone : MonoBehaviour
{
    [Header("Conditions")]
    public int requiredCoins = 5;
    public Text messageText;

    private bool playerInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
        CheckWinCondition();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = false;
        if (messageText) messageText.text = "";
    }

    private void Update()
    {
        if (playerInside)
            CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        var gm = GameManager.Instance;

        if (gm.Score >= requiredCoins && gm.HasTrophy)
        {
            gm.stopMusic();
            SceneManager.LoadScene("EndGame");

        }
    }
}