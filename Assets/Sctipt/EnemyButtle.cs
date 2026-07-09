using UnityEngine;

public class EnemyBattle : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public int attackDamage = 15;
    public float attackInterval = 3.0f;
    public float attackWarningTime = 1.0f;

    public Animator animator;

    public GameObject warningMark;

    private PlayerBattle player;

    private void Start()
    {
        currentHP = maxHP;
        player = FindObjectOfType<PlayerBattle>();

        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }

        StartCoroutine(EnemyAttackLoop());
    }

    private System.Collections.IEnumerator EnemyAttackLoop()
    {
        yield return new WaitForSeconds(1.5f);

        while (currentHP > 0 && player.currentHP > 0)
        {
            if (warningMark != null)
            {
                warningMark.SetActive(true);
            }

            Debug.Log("ìGÇ™çUåÇèÄîı");

            yield return new WaitForSeconds(attackWarningTime);

            if (warningMark != null)
            {
                warningMark.SetActive(false);
            }

            // çUåÇÉAÉjÉÅÅ[ÉVÉáÉìäJén
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // åïÇêUÇÈÇ‹Ç≈è≠Çµë“Ç¬
            yield return new WaitForSeconds(0.4f);

            // É_ÉÅÅ[ÉW
            player.TakeDamage(attackDamage);


            if (player != null && player.currentHP > 0)
            {
                player.TakeDamage(attackDamage);
                Debug.Log("ìGÇÃçUåÇÉqÉbÉg");
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        if (currentHP <= 0)
        {
            if (animator != null)
            {
                animator.SetTrigger("Die");
            }
        }
    }

}
