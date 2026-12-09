using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Header("종족별 적 프리팹")]
    [SerializeField] private GameObject[] demonPrefabs;
    [SerializeField] private GameObject[] elfPrefabs;
    [SerializeField] private GameObject[] skeletonPrefabs;

    [Header("적 생성 위치")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("스테이지별 적 생성 수")]
    [SerializeField] private int demonSpawnCount = 5;
    [SerializeField] private int elfSpawnCount = 5;
    [SerializeField] private int skeletonSpawnCount = 5;

    [Header("생성 위치 오차")]
    [SerializeField] private float spawnOffsetRadius = 0.3f;

    [Header("적 Sorting 설정")]
    [SerializeField] private string enemySortingLayerName = "Characters";
    [SerializeField] private int enemySortingOrder = 0;

    [Header("보스 프리팹")]
    [SerializeField] private GameObject[] bossPrefabs;

    [Header("보스 생성 위치")]
    [SerializeField] private Transform[] bossSpawnPoints;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 스테이지에 맞는 적 생성
    public void SpawnStageEnemies(int stage)
    {
        GameObject[] selectedPrefabs = null;
        int spawnCount = 0;

        switch (stage)
        {
            case 1:
                selectedPrefabs = demonPrefabs;
                spawnCount = demonSpawnCount;
                break;

            case 2:
                selectedPrefabs = elfPrefabs;
                spawnCount = elfSpawnCount;
                break;

            case 3:
                selectedPrefabs = skeletonPrefabs;
                spawnCount = skeletonSpawnCount;
                break;

            case 4:
                SpawnBosses();
                return;

            default:
                Debug.LogWarning("잘못된 스테이지 번호입니다.");
                return;
        }

        // 프리팹 확인
        if (selectedPrefabs == null || selectedPrefabs.Length == 0)
        {
            Debug.LogError("해당 스테이지의 적 프리팹이 등록되지 않았습니다.");
            return;
        }

        // 생성 위치 확인
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("적 생성 위치가 등록되지 않았습니다.");
            return;
        }

        // 프리팹 수와 생성 위치 수 확인
        if (selectedPrefabs.Length != spawnPoints.Length)
        {
            Debug.LogError(
                "적 프리팹 수와 SpawnPoint 수가 일치하지 않습니다."
            );
            return;
        }

        // SpawnPoint와 프리팹을 순서대로 연결하여 생성
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            GameObject prefab = selectedPrefabs[i];
            Transform spawnPoint = spawnPoints[i];

            if (prefab == null || spawnPoint == null)
            {
                Debug.LogWarning("프리팹 또는 SpawnPoint가 비어 있습니다. Index: " + i);
                continue;
            }

            Vector2 offset =
                Random.insideUnitCircle * spawnOffsetRadius;

            Vector3 spawnPosition =
                spawnPoint.position + (Vector3)offset;

            GameObject spawnedEnemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            // SpawnPoint의 GameObject Layer 적용
            SetLayerRecursively(
                spawnedEnemy,
                spawnPoint.gameObject.layer
            );

            // SpawnPoint의 Sorting 설정 적용
            ApplySortingFromSpawnPoint(
                spawnedEnemy,
                spawnPoint
            );
        }

        Debug.Log(
            "Stage " + stage + " 적 생성 완료: " + spawnPoints.Length + "마리"
        );
        // 남은 적 수 UI 갱신
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.RefreshEnemyCount();
        }
        /* 랜덤 생성
        // 적 생성
        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefab =
                selectedPrefabs[Random.Range(0, selectedPrefabs.Length)];

            Transform spawnPoint =
                spawnPoints[Random.Range(0, spawnPoints.Length)];

            Vector2 offset =
                Random.insideUnitCircle * spawnOffsetRadius;

            Vector3 spawnPosition =
                spawnPoint.position + (Vector3)offset;

            GameObject spawnedEnemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            SetLayerRecursively(
                spawnedEnemy,
                spawnPoint.gameObject.layer
            );

            // Sorting Layer 적용
            ApplySortingFromSpawnPoint(spawnedEnemy, spawnPoint);
        }

        Debug.Log(
            "Stage " + stage + " 적 생성 완료: " + spawnCount + "마리"
        );
        */
    }
    // 오브젝트와 모든 자식 오브젝트의 Layer 변경
    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    private void ApplySortingFromSpawnPoint(
    GameObject enemy,
    Transform spawnPoint)
    {
        // SpawnPoint 자체의 SortingGroup 가져오기
        SortingGroup spawnSortingGroup =
            spawnPoint.GetComponent<SortingGroup>();

        if (spawnSortingGroup == null)
        {
            Debug.LogWarning(
                spawnPoint.name + "에 SortingGroup이 없습니다."
            );
            return;
        }

        // 생성된 적의 SortingGroup 확인
        SortingGroup[] enemySortingGroups =
            enemy.GetComponentsInChildren<SortingGroup>(true);

        if (enemySortingGroups.Length > 0)
        {
            foreach (SortingGroup group in enemySortingGroups)
            {
                group.sortingLayerID = spawnSortingGroup.sortingLayerID;
                group.sortingOrder = spawnSortingGroup.sortingOrder;
            }
        }
        else
        {
            // SortingGroup이 없다면 SpriteRenderer에 직접 적용
            SpriteRenderer[] renderers =
                enemy.GetComponentsInChildren<SpriteRenderer>(true);

            foreach (SpriteRenderer renderer in renderers)
            {
                renderer.sortingLayerID =
                    spawnSortingGroup.sortingLayerID;

                renderer.sortingOrder =
                    spawnSortingGroup.sortingOrder;
            }
        }
    }
    // 최종 보스 3마리 생성
    private void SpawnBosses()
    {
        // 보스 프리팹 및 생성 위치 확인
        if (bossPrefabs == null || bossSpawnPoints == null ||
            bossPrefabs.Length != 3 || bossSpawnPoints.Length != 3)
        {
            Debug.LogError(
                "보스 프리팹과 생성 위치를 각각 3개씩 등록해야 합니다."
            );
            return;
        }

        // 비어 있는 항목이 있는지 확인
        for (int i = 0; i < 3; i++)
        {
            if (bossPrefabs[i] == null || bossSpawnPoints[i] == null)
            {
                Debug.LogError("보스 프리팹 또는 SpawnPoint가 비어 있습니다. Index: " + i);
                return;
            }
        }

        // 보스 3마리 생성
        for (int i = 0; i < 3; i++)
        {
            GameObject spawnedBoss = Instantiate(
                bossPrefabs[i],
                bossSpawnPoints[i].position,
                Quaternion.identity
            );

            // SpawnPoint의 GameObject Layer 적용
            SetLayerRecursively(
                spawnedBoss,
                bossSpawnPoints[i].gameObject.layer
            );

            // SpawnPoint의 Sorting 설정 적용
            ApplySortingFromSpawnPoint(
                spawnedBoss,
                bossSpawnPoints[i]
            );

            // 생성된 보스의 EnemyHealth 가져오기
            EnemyHealth bossHealth =
                spawnedBoss.GetComponent<EnemyHealth>();

            // 해당 보스의 체력 UI 연결
            if (bossHealth != null && GameHUD.Instance != null)
            {
                BossHealthBarUI bossBar =
                    GameHUD.Instance.GetBossHealthBar(i);

                bossHealth.SetBossHealthBar(bossBar);
            }
            else
            {
                Debug.LogError(
                    spawnedBoss.name + "의 EnemyHealth 또는 GameHUD를 찾을 수 없습니다."
                );
            }

            Debug.Log(spawnedBoss.name + " 생성 완료");
        }
        // 보스 생성 완료 후 남은 적 수 갱신
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.RefreshEnemyCount();
        }
        Debug.Log("===== FINAL BOSS SPAWN COMPLETE =====");
    }
}
