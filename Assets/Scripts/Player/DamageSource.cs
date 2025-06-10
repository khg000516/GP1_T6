using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSource : MonoBehaviour
{
    [SerializeField] private int damageAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (transform.parent.CompareTag("Enemy") && other.CompareTag("Enemy"))
        {
            Debug.Log("적이 적 공격!");
            return; //적이 적 공격하는 경우 예외처리
        }

        if (other.gameObject.GetComponent<EnemyHealth>())
        {
            EnemyHealth enemyHealth = other.gameObject.GetComponent<EnemyHealth>();
            enemyHealth.TakeDamage(damageAmount);
        }
        if (other.gameObject.GetComponent<PlayerHealth>())
        {
            Debug.Log("플레이어 히트");
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(damageAmount, transform.parent);
        }
    }
}
