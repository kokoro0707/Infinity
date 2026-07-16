using System.Collections;
using UnityEngine;

public class PlayerBattle : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 100;
    public int currentHP;

    [Header("攻撃")]
    public int attackDamage = 20;
    public float attackHitDelay = 0.4f;
    public float attackEndDelay = 0.4f;

    [Header("防御")]
    [Range(0f, 1f)]
    public float guardDamageRate = 0.3f;

    [Tooltip("ガード開始後、この秒数以内ならパリィ")]
    public float parryTime = 0.25f;

    [Header("回避")]
    public float dodgeDistance = 1.2f;
    public float dodgeTime = 0.25f;

    [Header("参照")]
    public Animator animator;

    public ParticleSystem slashEfect;

    public bool isAttacking;
    public bool isGuarding;
    public bool isDodging;
    public bool isDead;
    public bool isParrying;

    private float guardStartTime;

    private void Start()
    {
        currentHP = maxHP;
    }

    public void Attack(EnemyBattle enemy)
    {
        if (isParrying) return;
        if (enemy == null) return;
        if (isAttacking || isGuarding || isDodging || isDead) return;

        StartCoroutine(AttackCoroutine(enemy));
    }

    private IEnumerator AttackCoroutine(EnemyBattle enemy)
    {
        isAttacking = true;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
            if(slashEfect!=null)
            {
                slashEfect.Play();
            }
        }

        yield return new WaitForSeconds(attackHitDelay);

        if (enemy != null && enemy.currentHP > 0)
        {
            enemy.TakeDamage(attackDamage);
        }

        yield return new WaitForSeconds(attackEndDelay);

        isAttacking = false;
    }

    public DefenseResult ReceiveEnemyAttack(int damage)
    {
        if (isDead)
        {
            return DefenseResult.None;
        }

        if (isDodging)
        {
            Debug.Log("回避成功");
            return DefenseResult.Dodge;
        }

        if (isGuarding)
        {
            float guardElapsed = Time.time - guardStartTime;

            if (guardElapsed <= parryTime)
            {
                if (animator != null)
                {
                    animator.SetTrigger("Parry");
                }

                Debug.Log("パリィ成功");
                StartCoroutine(ParryCoroutine());
                return DefenseResult.Parry;
            }

            int guardDamage = Mathf.CeilToInt(damage * guardDamageRate);
            ApplyDamage(guardDamage);

            Debug.Log("ガード成功");
            return DefenseResult.Guard;
        }

        ApplyDamage(damage);
        return DefenseResult.Hit;
    }

    private void ApplyDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        if (currentHP <= 0)
        {
            Die();
            return;
        }

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        isGuarding = false;
        isDodging = false;
        isAttacking = false;

        if (animator != null)
        {
            animator.SetBool("Guard", false);
            animator.SetTrigger("Die");
        }
    }

    public void GuardStart()
    {
        if (isDead || isDodging || isAttacking) return;

        isGuarding = true;
        guardStartTime = Time.time;

        if (animator != null)
        {
            animator.SetBool("Guard", true);
        }
    }

    public void GuardEnd()
    {
        isGuarding = false;

        if (animator != null)
        {
            animator.SetBool("Guard", false);
        }
    }

    public void DodgeLeft()
    {
        if (isParrying) return;
        if (isDodging || isDead || isGuarding || isAttacking) return;

        StartCoroutine(DodgeCoroutine(-1));
    }

    public void DodgeRight()
    {
        if (isParrying) return;
        if (isDodging || isDead || isGuarding || isAttacking) return;

        StartCoroutine(DodgeCoroutine(1));
    }

    private IEnumerator DodgeCoroutine(int direction)
    {
        isDodging = true;

        if (animator != null)
        {
            animator.SetTrigger(direction < 0 ? "DodgeL" : "DodgeR");
        }

        Vector3 startPosition = transform.position;
        Vector3 dodgePosition =
            startPosition + transform.right * direction * dodgeDistance;

        float elapsed = 0f;

        while (elapsed < dodgeTime)
        {
            elapsed += Time.deltaTime;

            transform.position = Vector3.Lerp(
                startPosition,
                dodgePosition,
                elapsed / dodgeTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(0.15f);

        elapsed = 0f;

        while (elapsed < dodgeTime)
        {
            elapsed += Time.deltaTime;

            transform.position = Vector3.Lerp(
                dodgePosition,
                startPosition,
                elapsed / dodgeTime
            );

            yield return null;
        }

        transform.position = startPosition;
        isDodging = false;
    }
    private IEnumerator ParryCoroutine()
    {
        isParrying = true;

        animator.SetTrigger("Parry");

        yield return new WaitForSeconds(0.6f);

        isParrying = false;
    }

}

public enum DefenseResult
{
    None,
    Hit,
    Guard,
    Parry,
    Dodge
}
