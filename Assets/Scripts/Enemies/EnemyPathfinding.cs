using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPathfinding : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private Knockback knockback;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        knockback = GetComponent<Knockback>();
    }

    private void FixedUpdate()
    {
        if (knockback.gettingKnockedBack) { return; }

        rb.MovePosition(rb.position + moveDir * (moveSpeed * Time.fixedDeltaTime));
    }

    public void MoveTo(Vector2 targetPosition)
    {
        moveDir = targetPosition;

        // 이동 방향에 따라 Flip 처리
        if (moveDir.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = moveDir.x > 0 ? -1f : 1f;  // 오른쪽이면 -1, 왼쪽이면 1
            transform.localScale = scale;
        }
    }
}
