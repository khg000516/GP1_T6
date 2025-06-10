using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Transform weaponCollider;

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator animator;
    private Knockback knockback;
    private bool isAttacking = false;
    public static PlayerController Instance;

    private void Awake()
    {
        Instance = this;
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        knockback = GetComponent<Knockback>();

        // 공격 액션 바인딩
        playerControls.Attack.BasicAttack.performed += ctx => OnAttack();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void Update()
    {
        PlayerInput();
        UpdateAnimation();
        FlipToMouse();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
    }

    private void Move()
    {
        if (knockback.gettingKnockedBack) { return; }
        rb.MovePosition(rb.position + movement * (moveSpeed * Time.fixedDeltaTime));
    }

    private void UpdateAnimation()
    {
        // 캐릭터가 죽지 않은 경우에만 애니메이션 실행
        if (animator.GetBool("isDeath") || isAttacking) return;

        // 이동 중이면 이동 애니메이션 트리거 실행
        if (movement != Vector2.zero)
        {
            animator.SetBool("1_Move", true);
        }
        else
        {
            animator.SetBool("1_Move", false);
        }
    }
    private void OnAttack()
    {
        if (animator.GetBool("isDeath")) return;

        if (!isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // 공격 애니메이션 트리거
        animator.ResetTrigger("2_Attack");
        animator.SetTrigger("2_Attack");
        //weaponCollider.gameObject.SetActive(true);

        // 이동 중이라도 강제 정지
        animator.SetBool("1_Move", false);

        // 공격 애니메이션 길이만큼 대기
        //yield return new WaitForSeconds(0.25f);
        //weaponCollider.gameObject.SetActive(true); // 애니메이션 종료 직전에 피격 판정
        //yield return new WaitForSeconds(0.05f);
        //weaponCollider.gameObject.SetActive(false);
        //------애니메이션 자체에 함수 삽입------
        yield return new WaitForSeconds(0.3f);

        isAttacking = false;
    }

    /*private void OnAttack()
    {
        if (animator.GetBool("isDeath")) return;

        animator.ResetTrigger("2_Attack");
        animator.SetTrigger("2_Attack");
    }*/

    private void FlipToMouse()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 scale = transform.localScale;

        if (mouseWorldPos.x > transform.position.x)
        {
            scale.x = -Mathf.Abs(scale.x); // 오른쪽을 보도록
        }
        else
        {
            scale.x = Mathf.Abs(scale.x); // 왼쪽을 보도록
        }

        transform.localScale = scale;
    }
    public void EnableWeaponCollider()
    {
        weaponCollider.gameObject.SetActive(true);
    }

    public void DisableWeaponCollider()
    {
        weaponCollider.gameObject.SetActive(false);
    }
}