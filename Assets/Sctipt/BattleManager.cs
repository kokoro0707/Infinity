using UnityEngine;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;

public class BattleManager : MonoBehaviour
{
    public PlayerBattle player;
    public EnemyBattle enemy;

    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;
    public TMP_Text resultText;

    private bool isGameEnd;

    private Vector2 startTouchPos;
    private Vector2 endTouchPos;

    public float swipeThreshold = 80f;

    private void Start()
    {
        resultText.text = "";
    }

    private void Update()
    {
        UpdateUI();

        if (isGameEnd) return;

        CheckSwipeAttack();

        if (enemy.currentHP <= 0)
        {
            resultText.text = "WIN";
            isGameEnd = true;
        }
        else if (player.currentHP <= 0)
        {
            resultText.text = "LOSE";
            isGameEnd = true;
        }
    }

    private void CheckSwipeAttack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startTouchPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            endTouchPos = Input.mousePosition;

            Vector2 swipe = endTouchPos - startTouchPos;

            if (swipe.magnitude >= swipeThreshold)
            {
                player.Attack(enemy);
                Debug.Log("ÉXÉèÉCÉvçUåÇ");
            }
        }
    }

    private void UpdateUI()
    {
        playerHPText.text = "Player HP : " + player.currentHP;
        enemyHPText.text = "Enemy HP : " + enemy.currentHP;
    }

    public void OnGuardDown()
    {
        if (player == null) return;
        player.GuardStart();
    }

    public void OnGuardUp()
    {
        if (player == null) return;
        player.GuardEnd();
    }

    public void OnDodgeLeft()
    {
        player.DodgeLeft();
    }

    public void OnDodgeRight()
    {
        player.DodgeRight();
    }
}
