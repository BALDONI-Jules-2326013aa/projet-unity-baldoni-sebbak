using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;

    public AudioSource hitSource;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (hitSource)
            {
                hitSource.transform.parent = null;
                hitSource.Play();
                Destroy(hitSource.gameObject, hitSource.clip.length);
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
            return;
        }

    }
}