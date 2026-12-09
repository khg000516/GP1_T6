using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    [Header("Stage UI")]
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private TMP_Text enemyCountText;

    [Header("Player UI")]
    [SerializeField] private TMP_Text jobText;
    [SerializeField] private Slider playerHealthSlider;
    //[SerializeField] private TMP_Text playerHealthText;

    [Header("Boss UI")]
    [SerializeField] private GameObject bossHealthPanel;
    [SerializeField] private BossHealthBarUI[] bossHealthBars;

    [Header("Stage Notice UI")]
    [SerializeField] private GameObject stageNoticePanel;
    [SerializeField] private TMP_Text noticeText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(false);

        if (bossHealthBars != null)
        {
            foreach (BossHealthBarUI bar in bossHealthBars)
            {
                if (bar != null)
                    bar.Hide();
            }
        }
        if (stageNoticePanel != null)
            stageNoticePanel.SetActive(false);
    }

    private void Start()
    {
        // 선택한 캐릭터 직업 표시
        string selectedCharacter =
            PlayerPrefs.GetString("SelectedCharacter", "Warrior");

        SetPlayerJob(selectedCharacter);
    }

    // 스테이지 표시
    public void SetStage(int stage)
    {
        switch (stage)
        {
            case 1:
                stageText.text = "STAGE 1 (DEMON)";
                break;

            case 2:
                stageText.text = "STAGE 2 (ELF)";
                break;

            case 3:
                stageText.text = "STAGE 3 (SKELETON)";
                break;

            case 4:
                stageText.text = "STAGE 4 (BOSS)";
                break;
        }

        // 보스 스테이지에서만 보스 체력 UI 표시
        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(stage == 4);

        // 새로운 스테이지 시작 시 이전 체력바 초기화
        if (bossHealthBars != null)
        {
            foreach (BossHealthBarUI bar in bossHealthBars)
            {
                if (bar != null)
                    bar.Hide();
            }
        }

        Debug.Log("Stage UI 변경: " + stage);
    }

    // 남은 적 수 표시
    public void SetEnemyCount(int count)
    {
        if (enemyCountText != null)
            enemyCountText.text = "Remained ENEMY : " + count;
    }

    // 현재 존재하는 적 수 확인
    public void RefreshEnemyCount()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        SetEnemyCount(enemies.Length);
    }

    // 플레이어 직업 표시
    public void SetPlayerJob(string job)
    {
        if (jobText != null)
            jobText.text = job.ToUpper();
    }

    // 플레이어 체력 표시
    public void SetPlayerHealth(int currentHealth, int maxHealth)
    {
        if (playerHealthSlider != null)
        {
            playerHealthSlider.minValue = 0;
            playerHealthSlider.maxValue = Mathf.Max(1, maxHealth);
            playerHealthSlider.value =
                Mathf.Clamp(currentHealth, 0, maxHealth);
        }
        /*
        if (playerHealthText != null)
        {
            playerHealthText.text =
                currentHealth + " / " + maxHealth;
        }
        */
    }

    // 보스별 체력 UI 가져오기
    public BossHealthBarUI GetBossHealthBar(int index)
    {
        if (bossHealthBars == null ||
            index < 0 ||
            index >= bossHealthBars.Length)
        {
            Debug.LogError("잘못된 보스 체력바 인덱스: " + index);
            return null;
        }

        return bossHealthBars[index];
    }

    // 스테이지 안내 표시
    public void ShowStageNotice(string message)
    {
        if (stageNoticePanel == null || noticeText == null)
        {
            Debug.LogWarning("StageNotice UI가 연결되지 않았습니다.");
            return;
        }

        noticeText.text = message;
        stageNoticePanel.SetActive(true);
    }

    // 스테이지 안내 숨기기
    public void HideStageNotice()
    {
        if (stageNoticePanel != null)
        {
            stageNoticePanel.SetActive(false);
        }
    }
}
