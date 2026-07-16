using System.Collections;
using UnityEngine;

public class EnemyBattle : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 100;
    public int currentHP;

    [Header("攻撃")]
    public int attackDamage = 15;

    [Tooltip("攻撃後、次の攻撃まで待つ時間")]
    public float attackInterval = 3f;

    [Tooltip("！マークを表示してから攻撃アニメーションを始めるまでの時間")]
    public float attackWarningTime = 1f;

    [Tooltip("攻撃アニメーション開始からダメージ判定までの時間")]
    public float attackHitDelay = 0.4f;

    [Header("参照")]
    public PlayerBattle player;
    public Animator animator;
    public GameObject warningMark;

    [Header("状態")]
    public bool isAttacking;
    public bool isDead;
    public bool isParried;

    private Coroutine attackLoopCoroutine;

    private void Start()
    {
        currentHP = maxHP;

        // InspectorでPlayerが未設定なら自動で探す
        if (player == null)
        {
            player = FindObjectOfType<PlayerBattle>();
        }

        // 攻撃予告マークを最初は非表示
        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }

        attackLoopCoroutine = StartCoroutine(EnemyAttackLoop());
    }

    /// <summary>
    /// 敵が一定間隔で攻撃する処理
    /// </summary>
    private IEnumerator EnemyAttackLoop()
    {
        // ゲーム開始直後に少し待つ
        yield return new WaitForSeconds(1.5f);

        while (!isDead)
        {
            // Playerが見つからない場合
            if (player == null)
            {
                yield return null;
                continue;
            }

            // Playerが死亡していたら攻撃終了
            if (player.isDead)
            {
                yield break;
            }

            // パリィされてよろけている間は攻撃しない
            if (isParried)
            {
                yield return null;
                continue;
            }

            isAttacking = true;

            // 攻撃予告を表示
            if (warningMark != null)
            {
                warningMark.SetActive(true);
            }

            Debug.Log("敵が攻撃準備");

            // プレイヤーが防御や回避するための予告時間
            yield return new WaitForSeconds(attackWarningTime);

            if (isDead)
            {
                yield break;
            }

            // 攻撃予告を非表示
            if (warningMark != null)
            {
                warningMark.SetActive(false);
            }

            // 敵の攻撃アニメーション
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // 剣が当たるタイミングまで待つ
            yield return new WaitForSeconds(attackHitDelay);

            if (isDead)
            {
                yield break;
            }

            if (player != null && !player.isDead)
            {
                // プレイヤー側で
                // 被弾・ガード・パリィ・回避を判定する
                DefenseResult result =
                    player.ReceiveEnemyAttack(attackDamage);

                switch (result)
                {
                    case DefenseResult.Hit:
                        Debug.Log("敵の攻撃がヒット");
                        break;

                    case DefenseResult.Guard:
                        Debug.Log("プレイヤーがガード");
                        break;

                    case DefenseResult.Parry:
                        Debug.Log("プレイヤーがパリィ");
                        StartCoroutine(ParriedCoroutine());
                        break;

                    case DefenseResult.Dodge:
                        Debug.Log("プレイヤーが回避");
                        break;
                }
            }

            isAttacking = false;

            // 次の攻撃まで待つ
            yield return new WaitForSeconds(attackInterval);
        }
    }

    /// <summary>
    /// プレイヤーから攻撃を受けたとき
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        Debug.Log("敵が " + damage + " ダメージを受けた");

        if (currentHP <= 0)
        {
            Die();
            return;
        }

        // 被弾アニメーション
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
    }

    /// <summary>
    /// パリィされたときのよろけ処理
    /// </summary>
    private IEnumerator ParriedCoroutine()
    {
        if (isDead) yield break;

        isParried = true;
        isAttacking = false;

        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }

        if (animator != null)
        {
            animator.SetTrigger("Parried");
        }

        Debug.Log("敵がパリィされてよろけた");

        // よろけ時間
        yield return new WaitForSeconds(1f);

        isParried = false;
    }

    /// <summary>
    /// 敵の死亡処理
    /// </summary>
    private void Die()
    {
        if (isDead) return;

        isDead = true;
        isAttacking = false;
        isParried = false;

        currentHP = 0;

        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Debug.Log("敵が死亡した");
    }
}
