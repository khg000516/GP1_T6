using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Playing,
        GameOver,
        Clear
    }

    public GameState CurrentState { get; private set; }

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject clearPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CurrentState = GameState.Playing;

        Time.timeScale = 1.0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (clearPanel != null)
            clearPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.GameOver;
        // 게임 오버 효과음
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
        Debug.Log("===Game Over===");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        else
            Debug.LogError("GameOverPanel GameManager에 연결 X");

        StopEnemies();

        Time.timeScale = 0f;
    }

    private void StopEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            if (ai != null)
                ai.enabled = false;

            EnemyPathfinding pathfinding = enemy.GetComponent<EnemyPathfinding>();
            if (pathfinding != null)
                pathfinding.enabled = false;
        }
    }

    public void ClearGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Clear;
        // 게임 클리어 효과음
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameClear();
        }
        Debug.Log("===Game Clear===");

        if (clearPanel != null)
            clearPanel.SetActive(true);
        else
            Debug.LogError("ClearPanel이 GameManager에 연결되지 않았습니다.");
        // 일정 시간 후 메인 메뉴로 이동

        Time.timeScale = 0f;
    }
    // Clear 버튼 클릭 시 메인 메뉴 이동
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }
    public void CheckStageClear()
    {
        // 게임 오버 또는 클리어 상태라면 검사하지 않음
        if (CurrentState != GameState.Playing)
            return;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Debug.Log("남은 Enemy 수: " + enemies.Length);
        // 남은 적 수 UI 갱신
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetEnemyCount(enemies.Length);
        }
        // 아직 적이 남아 있다면 종료
        if (enemies.Length > 0)
            return;
        // StageManager 확인
        if (StageManager.Instance == null)
        {
            Debug.LogError("StageManager를 찾을 수 없습니다.");
            return;
        }

        int currentStage = StageManager.Instance.currentStage;

        Debug.Log("===== STAGE " + currentStage + " CLEAR =====");
        // Stage 1~3은 다음 스테이지로 이동
        if (currentStage < 4)
        {
            StageManager.Instance.NextStage();
        }
        // Stage 4는 최종 게임 클리어
        else
        {
            Debug.Log("===== FINAL BOSS CLEAR =====");
            StageManager.Instance.FinishFinalStage();
        }
    }
    public void CheckStageClearWithDelay()
    {
        StartCoroutine(CheckClearRoutine());
    }

    private IEnumerator CheckClearRoutine()
    {
        // 적이 Destroy 될 때까지 1프레임 대기
        yield return null;
        Debug.Log("남은 적 확인");
        CheckStageClear();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        Time.timeScale = 1f;
    }
}
