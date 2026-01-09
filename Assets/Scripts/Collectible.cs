using UnityEngine;

public class Collectible : MonoBehaviour
{
    public enum CollectibleType { Coin, Key, Trophy }
    public CollectibleType type;

    public AudioClip pickupSound;

    [Header("Visuals")]
    public Vector3 rotationSpeed = new Vector3(0, 90, 0);
    public float floatAmplitude = 0.25f;
    public float floatFrequency = 2f;

    [Header("Pickup Settings")]
    public float pickupDelay = 0.2f;
    private float spawnTime;

    [Header("Spawn Visuals")]
    public float popDuration = 0.3f;

    private Vector3 localStartPos;
    private Vector3 originalScale;
    private bool isPopping;
    private float popTimer;

    private void OnEnable()
    {
        spawnTime = Time.time;

        localStartPos = transform.localPosition;

        originalScale = transform.localScale;
        transform.localScale = Vector3.zero;

        isPopping = true;
        popTimer = 0f;
    }

    private void Update()
    {
        if (isPopping)
        {
            popTimer += Time.deltaTime;
            float t = Mathf.Clamp01(popTimer / popDuration);
            transform.localScale = Vector3.Lerp(
                Vector3.zero,
                originalScale,
                t * t * (3f - 2f * t)
            );

            if (t >= 1f)
                isPopping = false;
        }

        transform.Rotate(rotationSpeed * Time.deltaTime);

        transform.localPosition =
            localStartPos +
            Vector3.up * Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time - spawnTime < pickupDelay)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        GameManager.Instance.Collect(type);

        gameObject.SetActive(false);
    }
}
