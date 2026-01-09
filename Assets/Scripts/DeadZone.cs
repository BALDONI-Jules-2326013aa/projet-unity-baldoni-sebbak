using UnityEngine;
using BUT; // pour PlayerMovement

public class DeadZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm != null)
            gm.PlayerDied(other.gameObject, true);
    }
}