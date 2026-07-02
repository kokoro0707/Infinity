using UnityEngine;

public class EnemyBattle : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public int attackDamage = 15;
    public float attackInterval = 3.0f;
    public float attackWarningTime = 1.0f;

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

            Debug.Log("“G‚ªUŒ‚€”õ");

            yield return new WaitForSeconds(attackWarningTime);

            if (warningMark != null)
            {
                warningMark.SetActive(false);
            }

            if (player != null && player.currentHP > 0)
            {
                player.TakeDamage(attackDamage);
                Debug.Log("“G‚ÌUŒ‚ƒqƒbƒg");
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);
    }
}
