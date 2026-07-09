using UnityEngine;

public class PlayerBattle : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public Animator animator;

    public int attackDamage = 20;
    public float attackHitDelay = 0.4f;

    public bool isGuarding;
    public bool isDodging;
    public bool isAttacking;
    public bool isDead;

    public float dodgeDistance = 1.2f;
    public float dodgeTime = 0.25f;

    void Start()
    {
        currentHP = maxHP;
    }

    public void Attack(EnemyBattle enemy)
    {
        if (enemy == null) return;
        if (isAttacking || isDodging || isDead) return;

        StartCoroutine(AttackCoroutine(enemy));
    }

    private System.Collections.IEnumerator AttackCoroutine(EnemyBattle enemy)
    {
        isAttacking = true;

        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackHitDelay);

        if (enemy != null && enemy.currentHP > 0)
            enemy.TakeDamage(attackDamage);

        yield return new WaitForSeconds(0.4f);

        isAttacking = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (isDodging)
        {
            Debug.Log("‰ñ”ğ¬Œ÷");
            return;
        }

        if (isGuarding)
        {
            damage /= 2;
        }

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        if (currentHP <= 0)
        {
            isDead = true;

            if (animator != null)
                animator.SetTrigger("Die");

            return;
        }

        if (animator != null)
            animator.SetTrigger("Hit");
    }

    public void GuardStart()
    {
        if (isDead) return;

        isGuarding = true;

        if (animator != null)
            animator.SetBool("Guard", true);
    }

    public void GuardEnd()
    {
        isGuarding = false;

        if (animator != null)
            animator.SetBool("Guard", false);
    }

    public void DodgeLeft()
    {
        if (isDodging || isDead) return;
        StartCoroutine(DodgeCoroutine(-1));
    }

    public void DodgeRight()
    {
        if (isDodging || isDead) return;
        StartCoroutine(DodgeCoroutine(1));
    }

    private System.Collections.IEnumerator DodgeCoroutine(int direction)
    {
        isDodging = true;

        if (animator != null)
        {
            if (direction < 0)
                animator.SetTrigger("DodgeL");
            else
                animator.SetTrigger("DodgeR");
        }

        Vector3 start = transform.position;
        Vector3 end = start + new Vector3(direction * dodgeDistance, 0, 0);

        float timer = 0f;

        while (timer < dodgeTime)
        {
            timer += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, timer / dodgeTime);
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        timer = 0f;

        while (timer < dodgeTime)
        {
            timer += Time.deltaTime;
            transform.position = Vector3.Lerp(end, start, timer / dodgeTime);
            yield return null;
        }

        transform.position = start;
        isDodging = false;
    }
}
