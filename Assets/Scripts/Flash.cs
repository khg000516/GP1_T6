using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flash : MonoBehaviour
{
    [SerializeField] private Material whiteFlashMat;
    [SerializeField] private float restoreDefaultMatTime = .2f;

    private List<Material> defaultMats = new List<Material>();
    private SpriteRenderer[] spriteRenderers;
    private EnemyHealth enemyHealth;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        // 기본 머티리얼 저장
        foreach (var sr in spriteRenderers)
        {
            defaultMats.Add(sr.material);
        }
    }

    public IEnumerator FlashRoutine()
    {
        // 하얀색 머티리얼 적용
        foreach (var sr in spriteRenderers)
        {
            sr.material = whiteFlashMat;
        }

        yield return new WaitForSeconds(restoreDefaultMatTime);

        // 원래 머티리얼로 되돌리기
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].material = defaultMats[i];
        }

        //playerHealth.DetectDeath();
        //enemyHealth.DetectDeath();
        
    }
}