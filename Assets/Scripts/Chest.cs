using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Settings")]
    public string openTriggerName = "Open";
    public AudioClip openSound;

    [Header("Loot")]
    public GameObject lootPrefab;
    public Transform lootSpawnPoint;
    public float lootUpForce = 3f;

    private Animator animator;
    private bool isOpen = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isOpen) 
            return;

        if (GameManager.Instance.KeysCollected > 0)
        {
            GameManager.Instance.UseKey();
            OpenChest();
        }
   }

    private void OpenChest()
    {
        isOpen = true;

        if (animator != null)
            animator.SetTrigger(openTriggerName);

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position);

        if (lootPrefab != null && lootSpawnPoint != null)
        {
            GameObject loot = Instantiate(
                lootPrefab,
                lootSpawnPoint.position,
                Quaternion.identity
            );

            Rigidbody rb = loot.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(Vector3.up * lootUpForce, ForceMode.Impulse);

        }
    }
}