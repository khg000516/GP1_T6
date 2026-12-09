using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int startingHealth = 3;

    private int currentHealth;
    private Knockback knockback;
    private Flash flash;
    private Animator animator;
    private BossHealthBarUI bossHealthBar;
    private bool isDead = false;

    private void Awake()
    {
        flash = GetComponent<Flash>();
        knockback = GetComponent<Knockback>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentHealth = startingHealth;
        // 보스라면 체력 UI 초기화
        if (bossHealthBar != null)
        {
            bossHealthBar.SetHealth(
                currentHealth,
                startingHealth
            );
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        // 보스 체력 UI 갱신
        if (bossHealthBar != null)
        {
            bossHealthBar.SetHealth(
                currentHealth,
                startingHealth
            );
        }
        knockback.GetKnockedBack(PlayerController.Instance.transform, 5f);
        //DetectDeath();
        StartCoroutine(flash.FlashRoutine());
        DetectDeath();
    }

    public void DetectDeath()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            // 보스 사망 시 체력바 숨기기
            if (bossHealthBar != null)
            {
                bossHealthBar.Hide();
            }
            animator.SetTrigger("4_Death");

            // AI 멈춤
            EnemyAI ai = GetComponent<EnemyAI>();
            if (ai != null)
                ai.enabled = false;

            EnemyRangedAttack rangedAttack = GetComponent<EnemyRangedAttack>();
            if (rangedAttack != null)
                rangedAttack.enabled = false;

            // Rigidbody 멈춤
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;

            // 일정 시간 후 오브젝트 제거
            StartCoroutine(WaitForDeathAnimation());
        }
    }

    private IEnumerator WaitForDeathAnimation()
    {
        // death 애니메이션 길이에 맞춰서 대기
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        Debug.Log("적 Destroy: " + gameObject.name);
        GameManager.Instance.CheckStageClearWithDelay();
        Destroy(gameObject);

        /*// 남은 적 확인
        StartCoroutine(CheckClearAfterDestroy());*/
    }

    // 보스 체력 UI 연결
    public void SetBossHealthBar(BossHealthBarUI healthBar)
    {
        bossHealthBar = healthBar;

        if (bossHealthBar != null)
        {
            int health = currentHealth > 0
                ? currentHealth
                : startingHealth;

            bossHealthBar.SetHealth(health, startingHealth);
        }
    }

    /*private IEnumerator CheckClearAfterDestroy()
    {
        yield return null;
        Debug.Log("남은 적 확인");
        GameManager.Instance.CheckStageClear();
    }*/
}
