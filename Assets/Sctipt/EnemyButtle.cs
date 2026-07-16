using System.Collections;
using UnityEngine;

public class EnemyBattle : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 100;
    public int currentHP;

    [Header("攻撃")]
    public int attackDamage = 15;

    // 次の攻撃までの時間
    public float attackInterval = 3f;

    // 「！」表示時間
    public float attackWarningTime = 1f;

    // 攻撃アニメーションからヒットまで
    public float attackHitDelay = 0.4f;


    [Header("参照")]
    public PlayerBattle player;
    public Animator animator;
    public GameObject warningMark;


    [Header("状態")]
    public bool isAttacking;
    public bool isDead;
    public bool isStunned;

    public HPBarUI hpBar;

    void Start()
    {
        currentHP = maxHP;

        if (hpBar != null)
        {
            hpBar.SetHP(currentHP, maxHP);
        }

        // Inspector未設定なら自動取得
        if (player == null)
        {
            player = FindObjectOfType<PlayerBattle>();
        }

        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }

        StartCoroutine(EnemyAttackLoop());
    }



    //==============================
    // 敵攻撃処理
    //==============================

    IEnumerator EnemyAttackLoop()
    {
        yield return new WaitForSeconds(1.5f);


        while (!isDead)
        {
            // プレイヤー死亡
            if (player == null || player.isDead)
            {
                yield break;
            }


            // 怯み中なら待つ
            if (isStunned)
            {
                yield return null;
                continue;
            }


            isAttacking = true;


            // 攻撃予告表示
            if (warningMark != null)
            {
                warningMark.SetActive(true);
            }

            Debug.Log("敵攻撃準備");


            // 予告時間
            yield return new WaitForSeconds(attackWarningTime);



            // 攻撃予告OFF
            if (warningMark != null)
            {
                warningMark.SetActive(false);
            }



            // 攻撃アニメーション
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }


            // 剣が当たるタイミング
            yield return new WaitForSeconds(attackHitDelay);



            // プレイヤーへ攻撃
            if (player != null && !player.isDead)
            {
                DefenseResult result =
                    player.ReceiveEnemyAttack(attackDamage);


                switch (result)
                {
                    case DefenseResult.Hit:
                        Debug.Log("プレイヤーに命中");
                        break;


                    case DefenseResult.Guard:
                        Debug.Log("ガードされた");
                        break;


                    case DefenseResult.Parry:
                        Debug.Log("パリィされた");

                        StartCoroutine(StunCoroutine());
                        break;


                    case DefenseResult.Dodge:
                        Debug.Log("回避された");
                        break;
                }
            }


            isAttacking = false;


            // 次の攻撃まで待つ
            yield return new WaitForSeconds(attackInterval);
        }
    }



    //==============================
    // ダメージ処理
    //==============================

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;


        currentHP -= damage;

        currentHP = Mathf.Max(currentHP, 0);


        if (hpBar != null)
        {
            hpBar.SetHP(currentHP, maxHP);
        }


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




    //==============================
    // パリィで怯む
    //==============================

    IEnumerator StunCoroutine()
    {
        isStunned = true;
        isAttacking = false;


        // 攻撃予告消す
        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }


        // 被弾モーションで怯む
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }


        Debug.Log("敵が怯み中");


        // 怯み時間
        yield return new WaitForSeconds(0.8f);


        isStunned = false;


        Debug.Log("敵復帰");
    }



    //==============================
    // 死亡
    //==============================

    void Die()
    {
        if (isDead)
            return;


        isDead = true;

        isAttacking = false;


        if (warningMark != null)
        {
            warningMark.SetActive(false);
        }


        if (animator != null)
        {
            animator.SetTrigger("Die");
        }


        Debug.Log("敵死亡");
    }
}
