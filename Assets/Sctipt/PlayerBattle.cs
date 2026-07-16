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

    [Header("ガード")]
    public float guardDamageRate = 0.3f;

    // ガード開始からこの時間以内ならパリィ
    public float parryTime = 0.25f;

    [Header("回避")]
    public float dodgeDistance = 1.2f;
    public float dodgeTime = 0.25f;


    [Header("エフェクト")]
    public GameObject slashEffectPrefab;
    public Transform slashEffectPoint;

    public GameObject parryEffectPrefab;
    public Transform parryEffectPoint;


    [Header("UI")]
    public HPBarUI hpBar;


    [Header("Animator")]
    public Animator animator;


    [Header("状態")]
    public bool isAttacking;
    public bool isGuarding;
    public bool isDodging;
    public bool isParrying;
    public bool isDead;


    private float guardStartTime;



    void Start()
    {
        currentHP = maxHP;

        if (hpBar != null)
        {
            hpBar.SetHP(currentHP, maxHP);
        }
    }



    //==========================
    // 攻撃
    //==========================

    public void Attack(EnemyBattle enemy)
    {
        if (enemy == null) return;

        if (isAttacking || isGuarding || isDodging || isDead)
            return;


        StartCoroutine(AttackCoroutine(enemy));
    }


    IEnumerator AttackCoroutine(EnemyBattle enemy)
    {
        isAttacking = true;


        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }


        // 剣を振るまで待つ
        yield return new WaitForSeconds(attackHitDelay);



        // 斬撃エフェクト
        if (slashEffectPrefab != null &&
           slashEffectPoint != null)
        {
            Instantiate(
                slashEffectPrefab,
                slashEffectPoint.position,
                slashEffectPoint.rotation
            );
        }



        if (enemy != null && enemy.currentHP > 0)
        {
            enemy.TakeDamage(attackDamage);
        }


        yield return new WaitForSeconds(attackEndDelay);


        isAttacking = false;
    }



    //==========================
    // 敵攻撃を受ける
    //==========================

    public DefenseResult ReceiveEnemyAttack(int damage)
    {
        if (isDead)
            return DefenseResult.None;



        // 回避成功
        if (isDodging)
        {
            return DefenseResult.Dodge;
        }



        // ガード中
        if (isGuarding)
        {
            float time =
                Time.time - guardStartTime;


            // パリィ成功
            if (time <= parryTime)
            {
                StartCoroutine(ParryCoroutine());

                SpawnParryEffect();

                return DefenseResult.Parry;
            }



            // ガード成功
            int guardDamage =
                Mathf.CeilToInt(
                    damage * guardDamageRate
                );


            Damage(guardDamage);

            return DefenseResult.Guard;
        }



        // 通常被弾
        Damage(damage);

        return DefenseResult.Hit;
    }



    //==========================
    // ダメージ
    //==========================

    void Damage(int damage)
    {
        currentHP -= damage;

        currentHP =
            Mathf.Max(currentHP, 0);


        if (hpBar != null)
        {
            hpBar.SetHP(
                currentHP,
                maxHP
            );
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



    //==========================
    // パリィ
    //==========================

    IEnumerator ParryCoroutine()
    {
        isParrying = true;


        if (animator != null)
        {
            animator.SetBool(
                "Guard",
                false
            );

            animator.SetTrigger(
                "Parry"
            );
        }


        yield return new WaitForSeconds(0.6f);


        isParrying = false;
    }



    void SpawnParryEffect()
    {
        if (parryEffectPrefab == null)
            return;


        Vector3 pos =
            transform.position;


        Quaternion rot =
            Quaternion.identity;



        if (parryEffectPoint != null)
        {
            pos =
            parryEffectPoint.position;

            rot =
            parryEffectPoint.rotation;
        }



        Instantiate(
            parryEffectPrefab,
            pos,
            rot
        );
    }



    //==========================
    // ガード
    //==========================

    public void GuardStart()
    {
        if (isDead ||
           isAttacking ||
           isDodging)
            return;


        isGuarding = true;


        guardStartTime =
            Time.time;



        if (animator != null)
        {
            animator.SetBool(
                "Guard",
                true
            );
        }
    }



    public void GuardEnd()
    {
        isGuarding = false;


        if (animator != null)
        {
            animator.SetBool(
                "Guard",
                false
            );
        }
    }



    //==========================
    // 回避
    //==========================

    public void DodgeLeft()
    {
        if (isDodging || isDead)
            return;

        StartCoroutine(DodgeCoroutine(-1));
    }


    public void DodgeRight()
    {
        if (isDodging || isDead)
            return;

        StartCoroutine(DodgeCoroutine(1));
    }



    IEnumerator DodgeCoroutine(int direction)
    {
        isDodging = true;


        if (animator != null)
        {
            if (direction < 0)
                animator.SetTrigger("DodgeL");
            else
                animator.SetTrigger("DodgeR");
        }



        Vector3 start =
            transform.position;


        Vector3 end =
            start +
            transform.right *
            direction *
            dodgeDistance;



        float timer = 0;


        while (timer < dodgeTime)
        {
            timer += Time.deltaTime;

            transform.position =
                Vector3.Lerp(
                    start,
                    end,
                    timer / dodgeTime
                );

            yield return null;
        }


        yield return new WaitForSeconds(0.2f);


        isDodging = false;
    }



    //==========================
    // 死亡
    //==========================

    void Die()
    {
        isDead = true;

        isGuarding = false;
        isDodging = false;
        isAttacking = false;


        if (animator != null)
        {
            animator.SetBool(
                "Guard",
                false
            );

            animator.SetTrigger(
                "Die"
            );
        }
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
