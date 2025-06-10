using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Roaming,
        Chasing,
        Attacking
    }

    private State state;
    private EnemyPathfinding enemyPathfinding;
    private Transform player;
    private Animator animator;
    private bool isAttacking = false;

    [SerializeField] private float chaseRange = 4f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private Transform weaponCollider;

    private void Awake()
    {
        enemyPathfinding = GetComponent<EnemyPathfinding>();
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player")?.transform;
        state = State.Roaming;
    }

    private void Start()
    {
        StartCoroutine(StateMachine());
    }

    private IEnumerator StateMachine()
    {
        while (true)
        {
            switch (state)
            {
                case State.Roaming:
                    yield return StartCoroutine(RoamingRoutine());
                    break;
                case State.Chasing:
                    ChasingLogic();
                    break;
                case State.Attacking:
                    AttackingLogic();
                    break;
            }
            yield return null;
        }
    }

    private IEnumerator RoamingRoutine()
    {
        while(state == State.Roaming)
        {
            if (IsPlayerInChaseRange())
            {
                state = State.Chasing;
                yield break;
            }

            Vector2 roamDirection = GetRoamingDirection();
            enemyPathfinding.MoveTo(roamDirection);
            animator.SetBool("1_Move", true);
            yield return new WaitForSeconds(2f);
            enemyPathfinding.MoveTo(Vector2.zero);
            animator.SetBool("1_Move", false);
            yield return new WaitForSeconds(1f);
        }
    }

    private void ChasingLogic()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            state = State.Attacking;
            animator.SetBool("1_Move", false);
        }
        else if (distance > chaseRange)
        {
            state = State.Roaming;
        }
        else
        {
            Vector2 dir = (player.position - transform.position).normalized;
            enemyPathfinding.MoveTo(dir);
            animator.SetBool("1_Move", true);
        }
    }

    private void AttackingLogic()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > attackRange)
        {
            state = State.Chasing;
            animator.ResetTrigger("2_Attack");
        }
        else
        {
            enemyPathfinding.MoveTo(Vector2.zero);

            if (!isAttacking)
            {
                StartCoroutine(AttackRoutine());
            }

            Vector3 scale = transform.localScale;
            scale.x = player.position.x > transform.position.x ? -1f : 1f;
            transform.localScale = scale;
        }
    }
    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        animator.ResetTrigger("2_Attack");
        animator.SetTrigger("2_Attack");

        // 이동 중지
        animator.SetBool("1_Move", false);

        // 공격 타이밍 맞춰서 weaponCollider 활성화
        //yield return new WaitForSeconds(0.25f);
        //weaponCollider.gameObject.SetActive(true);
        //yield return new WaitForSeconds(0.05f);
        //weaponCollider.gameObject.SetActive(false);
        //------애니메이션 자체에 함수 삽입------
        yield return new WaitForSeconds(0.3f);

        isAttacking = false;
    }
    public void EnableWeaponCollider()
    {
        weaponCollider.gameObject.SetActive(true);
    }

    public void DisableWeaponCollider()
    {
        weaponCollider.gameObject.SetActive(false);
    }

    private Vector2 GetRoamingDirection()
    {
        return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
    }

    private bool IsPlayerInChaseRange()
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) < chaseRange;
    }
}
