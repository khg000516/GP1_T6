using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    // 현재 스테이지 번호
    // 1: 악마, 2: 엘프, 3: 해골, 4: 보스
    public int currentStage = 1;

    // 스테이지 진행 여부
    public bool isStageRunning = false;

    // 스테이지 전환 중복 실행 방지
    private bool isTransitioning = false;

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

    private void Start()
    {
        StartStage(1);
    }

    // 스테이지 시작
    public void StartStage(int stage)
    {
        currentStage = stage;
        isStageRunning = true;

        Debug.Log("Stage " + currentStage + " 시작");
        // 스테이지별 배경음악 재생
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayStageBGM(currentStage);
        }
        // 스테이지 UI 갱신
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetStage(currentStage);
        }
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.SpawnStageEnemies(currentStage);
        }
        else
        {
            Debug.LogError("EnemySpawner를 찾을 수 없습니다.");
        }
    }

    // 스테이지 종료
    public void EndStage()
    {
        isStageRunning = false;

        Debug.Log("Stage " + currentStage + " 종료");
    }

    // 다음 스테이지 진행
    public void NextStage()
    {
        if (!isStageRunning || isTransitioning)
            return;
        EndStage();

        isTransitioning = true;

        StartCoroutine(StageTransitionRoutine());
    }
    // 스테이지 전환 연출
    private IEnumerator StageTransitionRoutine()
    {
        // STAGE CLEAR 표시
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowStageNotice(
                "STAGE CLEAR"
            );
        }

        yield return new WaitForSeconds(1.5f);

        int nextStage = currentStage + 1;

        // 다음 스테이지 안내
        if (GameHUD.Instance != null)
        {
            if (nextStage == 2)
            {
                GameHUD.Instance.ShowStageNotice(
                    "STAGE 2\nELF"
                );
            }
            else if (nextStage == 3)
            {
                GameHUD.Instance.ShowStageNotice(
                    "STAGE 3\nSKELETON"
                );
            }
            else if (nextStage == 4)
            {
                GameHUD.Instance.ShowStageNotice(
                    "FINAL BOSS"
                );
            }
        }

        yield return new WaitForSeconds(1.5f);

        // 안내 UI 숨기기
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.HideStageNotice();
        }

        isTransitioning = false;

        // 다음 스테이지 시작
        StartStage(nextStage);
    }
    // 최종 보스 처치 후 게임 클리어
    public void FinishFinalStage()
    {
        if (!isStageRunning || isTransitioning)
            return;

        EndStage();

        isTransitioning = true;

        StartCoroutine(GameClearRoutine());
    }

    private IEnumerator GameClearRoutine()
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowStageNotice(
                "BOSS DEFEATED\nGAME CLEAR!"
            );
        }

        yield return new WaitForSeconds(2f);

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.HideStageNotice();
        }

        isTransitioning = false;

        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState == GameManager.GameState.Playing)
        {
            GameManager.Instance.ClearGame();
        }
    }
}
