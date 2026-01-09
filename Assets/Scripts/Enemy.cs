using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyState { Patrolling, Chasing }
    public EnemyState state = EnemyState.Patrolling;

    public GameObject player;
    public AudioSource deathSource;

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 patrolCenter;
    private Vector3 currentPatrolTarget;

    public float gravity = -9.81f;

    public float patrolRadius = 3f;
    public float patrolSpeed = 1.5f;

    public float detectionRange = 5f;
    public float moveSpeed = 2f;
    public float stopDistance = 1.5f;
    public float rotationSpeed = 5f;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        if (!player)
            player = GameObject.FindGameObjectWithTag("Player");

        patrolCenter = transform.position;
        currentPatrolTarget = GetNewPatrolPoint();
    }

    private void Update()
    {
        if (!player) return;

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        float dist = Vector3.Distance(transform.position, player.transform.position);
        state = dist <= detectionRange ? EnemyState.Chasing : EnemyState.Patrolling;

        Vector3 move = state == EnemyState.Chasing
            ? ChasePlayer()
            : Patrol();

        controller.Move(move * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }

    private Vector3 Patrol()
    {
        Vector3 dir = currentPatrolTarget - transform.position;
        dir.y = 0;

        if (dir.magnitude < 0.3f)
            currentPatrolTarget = GetNewPatrolPoint();

        dir.Normalize();
        Rotate(dir);

        return dir * patrolSpeed;
    }

    private Vector3 GetNewPatrolPoint()
    {
        Vector2 rnd = Random.insideUnitCircle * patrolRadius;
        return patrolCenter + new Vector3(rnd.x, 0, rnd.y);
    }

    private Vector3 ChasePlayer()
    {
        Vector3 dir = player.transform.position - transform.position;
        dir.y = 0;

        if (dir.magnitude <= stopDistance)
            return Vector3.zero;

        dir.Normalize();
        Rotate(dir);

        return dir * moveSpeed;
    }

    private void Rotate(Vector3 dir)
    {
        if (dir == Vector3.zero) return;

        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            rotationSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied(other.gameObject);
            return;
        }

        if (other.CompareTag("PlayerAttack"))
        {
            if (deathSource)
            {
                deathSource.transform.parent = null;
                deathSource.Play();
                Destroy(deathSource.gameObject, deathSource.clip.length);
            }

            Destroy(gameObject);
        }
    }
}