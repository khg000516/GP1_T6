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

    [Header("Archer Ranged Attack")]
    [SerializeField] private GameObject arrowProjectilePrefab;
    [SerializeField] private int arrowProjectileDamage = 2;
    [SerializeField] private float arrowShootCooldown = 0.4f;

    [Header("Mage Ranged Attack")]
    [SerializeField] private GameObject magicProjectilePrefab;
    [SerializeField] private int magicProjectileDamage = 2;
    [SerializeField] private float magicShootCooldown = 0.4f;

    [Header("Common Ranged Attack")]
    [SerializeField] private Transform firePoint;

    private float lastShootTime;
    private string selectedCharacter;
    // Animation Event에서 사용할 투사체 정보
    private GameObject pendingProjectilePrefab;
    private int pendingProjectileDamage;
    private bool hasPendingRangedAttack;

    private void Awake()
    {
        Instance = this;
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        knockback = GetComponent<Knockback>();

        // 현재 선택한 캐릭터 정보 불러오기
        selectedCharacter =
            PlayerPrefs.GetString("SelectedCharacter", "Warrior");
        // 공격 액션 바인딩
        playerControls.Attack.BasicAttack.performed += ctx => OnAttack();
    }
    public void SetAnimator(Animator targetAnimator)
    {
        animator = targetAnimator;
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
        HandleRangedAttack();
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

        // 이동 중이라도 강제 정지
        animator.SetBool("1_Move", false);

        yield return new WaitForSeconds(0.3f);

        isAttacking = false;
    }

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
        if (weaponCollider == null)
        {
            Debug.LogError("Weapon Collider가 연결되지 않았습니다.");
            return;
        }

        weaponCollider.gameObject.SetActive(true);
        // 전사 공격 효과음
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCharacterAttack(selectedCharacter);
        }
        Debug.Log("[Melee] Weapon Collider ON");
    }

    public void DisableWeaponCollider()
    {
        if (weaponCollider == null)
        {
            Debug.LogError("Weapon Collider가 연결되지 않았습니다.");
            return;
        }

        weaponCollider.gameObject.SetActive(false);
        Debug.Log("[Melee] Weapon Collider OFF");
    }

    private void HandleRangedAttack()
    {
        if (animator.GetBool("isDeath"))
            return;

        if (!Input.GetMouseButtonDown(1))
            return;

        GameObject selectedProjectile = null;
        int selectedDamage = 0;
        float selectedCooldown = 0f;

        // 캐릭터별 공격 애니메이션 Trigger
        string animationTrigger = null;

        // 선택한 캐릭터에 따라 투사체 결정
        switch (selectedCharacter)
        {
            case "Archer":
                selectedProjectile = arrowProjectilePrefab;
                selectedDamage = arrowProjectileDamage;
                selectedCooldown = arrowShootCooldown;
                animationTrigger = "BowAttack";
                break;

            case "Mage":
                selectedProjectile = magicProjectilePrefab;
                selectedDamage = magicProjectileDamage;
                selectedCooldown = magicShootCooldown;
                animationTrigger = "MagicAttack";
                break;

            case "Warrior":
                // 전사는 원거리 공격 불가능
                return;

            default:
                Debug.LogWarning(
                    "알 수 없는 캐릭터입니다: " + selectedCharacter
                );
                return;
        }

        if (Time.time < lastShootTime + selectedCooldown)
            return;
        if (hasPendingRangedAttack)
            return;

        if (selectedProjectile == null || firePoint == null)
        {
            Debug.LogWarning("Projectile Prefab 또는 Fire Point가 설정되지 않았습니다.");
            return;
        }
        // Animation Event에서 사용할 정보 저장
        pendingProjectilePrefab = selectedProjectile;
        pendingProjectileDamage = selectedDamage;
        hasPendingRangedAttack = true;
        /*
        Vector3 mouseWorldPosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 shootDirection =
            (Vector2)(mouseWorldPosition - firePoint.position);

        if (shootDirection.sqrMagnitude < 0.001f)
            return;

        GameObject projectile = Instantiate(
            selectedProjectile,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectileScript = projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                shootDirection,
                gameObject,
                selectedDamage
            );
        }
        else
        {
            Debug.LogError("투사체 프리팹에 Projectile 컴포넌트가 없습니다.");
            Destroy(projectile);
            return;
        }
        */

        // 캐릭터별 원거리 공격 애니메이션 실행
        animator.ResetTrigger(animationTrigger);
        animator.SetTrigger(animationTrigger);

        lastShootTime = Time.time;
    }

    public void FireRangedProjectile()
    {
        // 대기 중인 원거리 공격이 없으면 실행하지 않음
        if (!hasPendingRangedAttack)
            return;

        // 한 번의 Animation Event에 한 번만 발사
        hasPendingRangedAttack = false;

        GameObject projectilePrefab = pendingProjectilePrefab;
        int damage = pendingProjectileDamage;

        pendingProjectilePrefab = null;

        if (animator == null || animator.GetBool("isDeath"))
            return;

        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("투사체 Prefab 또는 Fire Point가 없습니다.");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogWarning("Main Camera를 찾을 수 없습니다.");
            return;
        }

        // 발사하는 순간의 마우스 위치를 기준으로 방향 계산
        Vector3 mouseWorldPosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 shootDirection =
            (Vector2)(mouseWorldPosition - firePoint.position);

        if (shootDirection.sqrMagnitude < 0.001f)
            return;

        // 투사체 생성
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
                shootDirection,
                gameObject,
                damage
            );
            // 원거리 공격 효과음
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCharacterAttack(selectedCharacter);
            }
            Debug.Log("[Ranged Attack] 투사체 발사 완료");
        }
        else
        {
            Debug.LogError(
                "투사체 프리팹에 Projectile 컴포넌트가 없습니다."
            );

            Destroy(projectile);
        }
    }

    // 피격 등으로 원거리 공격 애니메이션이 중단되었을 때 호출
    public void CancelPendingRangedAttack()
    {
        if (!hasPendingRangedAttack)
            return;

        // 대기 중인 공격 정보 초기화
        hasPendingRangedAttack = false;
        pendingProjectilePrefab = null;
        pendingProjectileDamage = 0;

        // 실행 대기 중인 애니메이션 Trigger 초기화
        if (animator != null)
        {
            animator.ResetTrigger("BowAttack");
            animator.ResetTrigger("MagicAttack");
        }

        Debug.Log("[Ranged] 피격으로 대기 중인 원거리 공격 취소");
    }
}