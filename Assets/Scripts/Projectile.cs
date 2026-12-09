using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 1;

    [Header("Rotation Settings")]
    [SerializeField] private bool rotateToDirection = true;
    [SerializeField] private float rotationOffset = 90f;

    private Vector2 direction;
    private GameObject owner;
    private bool isInitialized;

    private SpriteRenderer projectileRenderer;

    private void Awake()
    {
        projectileRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
        Vector2 shootDirection,
        GameObject shooter,
        int projectileDamage = -1)
    {
        if (shooter == null)
        {
            Destroy(gameObject);
            return;
        }

        direction = shootDirection.normalized;
        owner = shooter;

        if (projectileDamage >= 0)
            damage = projectileDamage;

        isInitialized = true;

        SetSortingLayer(shooter);
        UpdateRotation();

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (!isInitialized)
            return;

        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    private void UpdateRotation()
    {
        if (!rotateToDirection)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            angle + rotationOffset
        );
    }

    private void SetSortingLayer(GameObject shooter)
    {
        if (projectileRenderer == null)
            return;

        SortingGroup sortingGroup =
            shooter.GetComponentInChildren<SortingGroup>();

        if (sortingGroup != null)
        {
            projectileRenderer.sortingLayerID =
                sortingGroup.sortingLayerID;

            projectileRenderer.sortingOrder =
                sortingGroup.sortingOrder + 1;

            return;
        }

        SpriteRenderer shooterRenderer =
            shooter.GetComponentInChildren<SpriteRenderer>();

        if (shooterRenderer != null)
        {
            projectileRenderer.sortingLayerID =
                shooterRenderer.sortingLayerID;

            projectileRenderer.sortingOrder =
                shooterRenderer.sortingOrder + 1;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isInitialized || owner == null)
            return;

        if (other.transform.root.gameObject == owner)
            return;

        if (owner.CompareTag("Player"))
        {
            EnemyHealth enemy =
                other.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                return;

            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (owner.CompareTag("Enemy"))
        {
            PlayerHealth player =
                other.GetComponentInParent<PlayerHealth>();

            if (player == null)
                return;

            player.TakeDamage(damage, owner.transform);
            Destroy(gameObject);
        }
    }
}
