using UnityEngine;

public class PlayerBattle : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public bool isGuarding;
    public bool isDodging;

    public Animator animator;

    public bool isAttacking;
    public float attackHitDelay = 0.4f;
    public int attackDamage = 20;

    private void Start()
    {
        currentHP = maxHP;
    }

    public void Attack(EnemyBattle enemy)
    {
        if (enemy == null) return;
        if (isAttacking) return;
        if (isDodging) return;

        StartCoroutine(AttackCoroutine(enemy));
    }

    private System.Collections.IEnumerator AttackCoroutine(EnemyBattle enemy)
    {
        isAttacking = true;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(attackHitDelay);

        if (enemy != null && enemy.currentHP > 0)
        {
            enemy.TakeDamage(attackDamage);
            Debug.Log("UŒ‚ƒqƒbƒg");
        }

        yield return new WaitForSeconds(0.4f);

        isAttacking = false;
    }



    public void TakeDamage(int damage)
    {
        if (isDodging)
        {
            Debug.Log("‰ñ”ğ¬Œ÷");
            return;
        }

        if (isGuarding)
        {
            damage /= 2;
            Debug.Log("ƒK[ƒh‚ÅŒyŒ¸");
        }

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);
    }

    public void GuardStart()
    {
        isGuarding = true;
    }

    public void GuardEnd()
    {
        isGuarding = false;
    }

    public void Dodge()
    {
        StartCoroutine(DodgeCoroutine());
    }

    private System.Collections.IEnumerator DodgeCoroutine()
    {
        isDodging = true;
        Debug.Log("‰ñ”ğ’†");

        yield return new WaitForSeconds(0.5f);

        isDodging = false;
    }
}
