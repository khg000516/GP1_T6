using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float knockBackThrustAmount = 10f;
    [SerializeField] private float damageRecoveryTime = 1f;

    private int currentHealth;
    private bool canTakeDamage = true;
    private Knockback knockback;
    private Flash flash;
    private Animator animator;

    private void Awake()
    {
        flash = GetComponent<Flash>();
        knockback = GetComponent<Knockback>();
        animator = GetComponent<Animator>();
    }

    // 캐릭터 외형 생성 후 Animator 교체
    public void SetAnimator(Animator targetAnimator)
    {
        animator = targetAnimator;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        // 플레이어 최초 체력 UI 표시
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetPlayerHealth(
                currentHealth,
                maxHealth
            );
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        EnemyAI enemy = other.gameObject.GetComponent<EnemyAI>();

        if (enemy && canTakeDamage)
        {
            TakeDamage(1, other.gameObject.transform);
            //knockback.GetKnockedBack(other.gameObject.transform, knockBackThrustAmount);
            //(flash.FlashRoutine());
        }
    }

    public void TakeDamage(int damage, Transform attackerTransform)
    {
        if (!canTakeDamage)
            return;
        canTakeDamage = false;
        // 원거리 공격 대기 상태 초기화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.CancelPendingRangedAttack();
        }
        // 플레이어 피격 효과음
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPlayerHit();
        }
        currentHealth -= damage;
        // 플레이어 체력 UI 갱신
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetPlayerHealth(
                currentHealth,
                maxHealth
            );
        }
        StartCoroutine(DamageRecoveryRoutine());
        knockback.GetKnockedBack(attackerTransform, knockBackThrustAmount); // 넉백 처리
        StartCoroutine(flash.FlashRoutine());
        Debug.Log("체력: " + currentHealth);
        DetectDeath();
    }

    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        canTakeDamage = true;
    }

    public void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            if (animator != null)
            {
                animator.SetTrigger("4_Death");
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
            PlayerController controller =
                GetComponent<PlayerController>();

            if (controller != null)
            {
                controller.enabled = false;
            }

            // 일정 시간 후 오브젝트 제거
            StartCoroutine(WaitForDeathAnimation());
  
            // ▶ Enemy 태그를 가진 모든 오브젝트의 AI 스크립트 비활성화
            /*GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                EnemyAI ai = enemy.GetComponent<EnemyAI>();
                if (ai != null) ai.enabled = false;

                EnemyPathfinding pathfinding = enemy.GetComponent<EnemyPathfinding>();
                if (pathfinding != null) pathfinding.enabled = false;

                Animator ani = enemy.GetComponent<Animator>();
                if (ani != null) ani.enabled = false;
            }*/
        }
    }

    private IEnumerator WaitForDeathAnimation()
    {
        // death 애니메이션 길이에 맞춰서 대기
        //yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        yield return new WaitForSeconds(0.9f);
        Debug.Log("게임오버호출전");
        GameManager.Instance.GameOver(); //추가
        Debug.Log("게임오버호출후");
        //gameObject.SetActive(false);
        //Destroy(gameObject);
    }
}
