using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    [Header("Ranged Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int projectileDamage = 1;
    [SerializeField] private float attackRange = 6f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Attack Animation")]
    [SerializeField] private string attackTriggerName = "BowAttack";

    private Transform player;
    private float lastAttackTime;
    private Animator animator;

    // Animation Event에서 사용할 정보
    private GameObject pendingProjectilePrefab;
    private int pendingProjectileDamage;
    private bool hasPendingRangedAttack = false;

    private bool isDead = false;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("Player 태그를 가진 오브젝트를 찾을 수 없습니다.");
    }

    private void Update()
    {
        if (player == null || projectilePrefab == null || firePoint == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // 플레이어가 사거리 밖이면 발사하지 않음
        if (distance > attackRange)
            return;

        // 공격 쿨다운 확인
        if (Time.time < lastAttackTime + attackCooldown)
            return;
        // 이전 공격 애니메이션이 진행 중이면 대기
        if (hasPendingRangedAttack)
            return;
        HandleRangedAttack();
        //ShootAtPlayer();
        //lastAttackTime = Time.time;
    }
    // 원거리 공격 시작
    private void HandleRangedAttack()
    {
        if (animator == null)
        {
            Debug.LogWarning(
                gameObject.name + "의 Animator를 찾을 수 없습니다."
            );
            return;
        }

        // Animation Event에서 사용할 정보 저장
        pendingProjectilePrefab = projectilePrefab;
        pendingProjectileDamage = projectileDamage;
        hasPendingRangedAttack = true;

        // 원거리 공격 애니메이션 실행
        animator.ResetTrigger(attackTriggerName);
        animator.SetTrigger(attackTriggerName);

        lastAttackTime = Time.time;

        Debug.Log(
            gameObject.name + " 원거리 공격 애니메이션 실행: "
            + attackTriggerName
        );
    }
    // Animation Event에서 호출
    public void FireRangedProjectile()
    {
        if (!hasPendingRangedAttack)
            return;

        // 투사체 정보 임시 저장
        GameObject selectedProjectile = pendingProjectilePrefab;
        int selectedDamage = pendingProjectileDamage;

        // 대기 상태 초기화
        hasPendingRangedAttack = false;
        pendingProjectilePrefab = null;
        pendingProjectileDamage = 0;

        if (selectedProjectile == null ||
            firePoint == null ||
            player == null)
        {
            Debug.LogWarning("투사체 생성에 필요한 정보가 없습니다.");
            return;
        }

        // 현재 플레이어 방향 계산
        Vector2 direction =
            (Vector2)(player.position - firePoint.position);

        if (direction.sqrMagnitude < 0.001f)
            return;

        // 투사체 생성
        GameObject projectile = Instantiate(
            selectedProjectile,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                gameObject,
                selectedDamage
            );

            Debug.Log(
                gameObject.name + " 투사체 발사 완료"
            );
        }
        else
        {
            Debug.LogError(
                "투사체 프리팹에 Projectile 컴포넌트가 없습니다."
            );

            Destroy(projectile);
        }
    }
    // 사망 시 대기 중인 공격 취소
    public void CancelPendingRangedAttack()
    {
        isDead = true;
        hasPendingRangedAttack = false;
        pendingProjectilePrefab = null;
        pendingProjectileDamage = 0;

        if (animator != null)
        {
            animator.ResetTrigger(attackTriggerName);
        }
    }
    /*
    private void ShootAtPlayer()
    {
        Vector2 direction =
            (Vector2)(player.position - firePoint.position);

        if (direction.sqrMagnitude < 0.001f)
            return;
        // 원거리 공격 애니메이션 실행
        if (animator != null)
        {
            animator.ResetTrigger(attackTriggerName);
            animator.SetTrigger(attackTriggerName);
        }
        else
        {
            Debug.LogWarning(
                gameObject.name + "의 Animator를 찾을 수 없습니다."
            );
        }
        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                gameObject,
                projectileDamage
            );
        }
        else
        {
            Debug.LogError("투사체 프리팹에 Projectile 컴포넌트가 없습니다.");
            Destroy(projectile);
        }
    }*/
}
