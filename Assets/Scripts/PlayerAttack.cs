using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("Projectile")]
    public GameObject fireballPrefab;
    public Transform firePoint;

    [Header("Cooldown")]
    public float attackCooldown = 0.7f;

    [Header("UI")]
    public Text reloadText;

    private bool canAttack = true;
    private Coroutine attackCoroutine;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            attackCoroutine = StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;


        SpawnFireball();

        yield return StartCoroutine(ReloadMessage());

        canAttack = true;
    }

    private void SpawnFireball()
    {
        if (!fireballPrefab)
        {
            return;
        }

        Vector3 spawnPos = firePoint
            ? firePoint.position
            : transform.position + transform.forward * 1.2f + Vector3.up * 1f;

        Quaternion spawnRot = transform.rotation;

        Instantiate(fireballPrefab, spawnPos, spawnRot);
    }

    private IEnumerator ReloadMessage()
    {
        if (!reloadText)
        {
            yield return new WaitForSeconds(attackCooldown);
            yield break;
        }

        reloadText.text = ".";
        yield return new WaitForSeconds(attackCooldown / 3f);

        reloadText.text = "..";
        yield return new WaitForSeconds(attackCooldown / 3f);

        reloadText.text = "...";
        yield return new WaitForSeconds(attackCooldown / 3f);

        reloadText.text = "Prêt";
    }
}
