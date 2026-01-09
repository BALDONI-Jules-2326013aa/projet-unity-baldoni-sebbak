using UnityEngine;

public class TeleportZone : MonoBehaviour
{
    public Transform destination;
    public KeyCode teleportKey = KeyCode.E;
    public AudioSource teleportSource;

    private bool playerInside;
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        player = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        player = null;
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(teleportKey))
            Teleport();
    }

    private void Teleport()
    {
        if (!destination || !player) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        player.transform.position = destination.position;

        if (cc) cc.enabled = true;

        if (teleportSource)
            teleportSource.Play();

        playerInside = false;
        player = null;
    }
}