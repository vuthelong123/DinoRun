using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Quản lý vòng lặp game DinoRun: tính điểm, lưu điểm cao nhất (PlayerPrefs),
/// tăng tốc độ theo thời gian, xử lý va chạm Game Over và chơi lại (Restart).
/// </summary>
public class GameManager : MonoBehaviour
{
    private const string HighScorePrefKey = "DinoRun_HighScore";

    [Header("Tham chiếu hệ thống")]
    [SerializeField] private PlayerController player;
    [SerializeField] private MapController mapController;
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private ObstacleSpawner obstacleSpawner;
    [SerializeField] private GameHUDController hudController;
    [SerializeField] private AudioManager audioManager;

    [Header("Tốc độ & Tính điểm")]
    [SerializeField, Min(0.1f)] private float baseGroundSpeed = 5f;
    [SerializeField, Min(0f)] private float speedAccelerationPerSecond = 0.025f;
    [SerializeField, Min(1f)] private float maxSpeedMultiplier = 2.2f;
    [SerializeField, Min(1f)] private float scorePerSecond = 10f;
    [SerializeField, Min(0f)] private float restartInputDelay = 0.35f;

    private float rawScore;
    private int currentScore;
    private int highScore;
    private float speedMultiplier = 1f;
    private bool isWaitingToStart;
    private bool isGameOver;
    private float gameOverTime;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;
    public bool IsWaitingToStart => isWaitingToStart;
    public bool IsGameOver => isGameOver;
    public float CurrentSpeedMultiplier => speedMultiplier;

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt(HighScorePrefKey, 0);
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnJumped += HandlePlayerJumped;
            player.OnHazardHit += HandlePlayerHitHazard;
        }

        if (hudController != null)
        {
            hudController.OnRestartClicked += RestartGame;
            hudController.OnQuitClicked += QuitGame;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnJumped -= HandlePlayerJumped;
            player.OnHazardHit -= HandlePlayerHitHazard;
        }

        if (hudController != null)
        {
            hudController.OnRestartClicked -= RestartGame;
            hudController.OnQuitClicked -= QuitGame;
        }
    }

    private void Start()
    {
        EnterWaitingToStart();
    }

    private void Update()
    {
        if (isWaitingToStart)
        {
            CheckStartInput();
            return;
        }

        if (isGameOver)
        {
            CheckRestartHotkey();
            return;
        }

        speedMultiplier = Mathf.Min(
            maxSpeedMultiplier,
            speedMultiplier + speedAccelerationPerSecond * Time.deltaTime
        );

        rawScore += scorePerSecond * speedMultiplier * Time.deltaTime;
        int newScore = Mathf.FloorToInt(rawScore);

        if (newScore != currentScore)
        {
            currentScore = newScore;
            int displayBest = Mathf.Max(highScore, currentScore);
            if (hudController != null)
            {
                hudController.UpdateScore(currentScore, displayBest);
            }

            if (dayNightCycle != null)
            {
                dayNightCycle.UpdateForScore(currentScore);
            }
        }

        if (mapController != null)
        {
            mapController.SetSpeedMultiplier(speedMultiplier);
        }

        if (obstacleSpawner != null)
        {
            obstacleSpawner.UpdateGameState(baseGroundSpeed * speedMultiplier, currentScore);
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        gameOverTime = Time.unscaledTime;

        bool isNewBest = currentScore > highScore;
        if (isNewBest)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt(HighScorePrefKey, highScore);
            PlayerPrefs.Save();
        }

        if (mapController != null)
        {
            mapController.SetScrolling(false);
        }

        if (obstacleSpawner != null)
        {
            obstacleSpawner.StopSpawning();
        }

        if (player != null)
        {
            player.Die();
        }

        if (audioManager != null)
        {
            audioManager.PlayHurtGameOver();
        }

        if (hudController != null)
        {
            hudController.UpdateScore(currentScore, highScore);
            hudController.ShowGameOver(currentScore, highScore, isNewBest);
        }
    }

    public void StartGame()
    {
        if (!isWaitingToStart)
        {
            return;
        }

        StartNewRun();

        if (audioManager != null)
        {
            audioManager.PlayStartGame();
        }
    }

    public void RestartGame()
    {
        StartNewRun();

        if (audioManager != null)
        {
            audioManager.PlayMusic(restartFromBeginning: true);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void EnterWaitingToStart()
    {
        isWaitingToStart = true;
        isGameOver = false;
        rawScore = 0f;
        currentScore = 0;
        speedMultiplier = 1f;

        if (audioManager != null)
        {
            audioManager.StopMusic();
        }

        if (player != null)
        {
            player.SetWaitingToStart();
        }

        if (mapController != null)
        {
            mapController.SetSpeedMultiplier(1f);
            mapController.SetScrolling(false);
        }

        if (dayNightCycle != null)
        {
            dayNightCycle.ResetToDayImmediate();
        }

        if (obstacleSpawner != null)
        {
            obstacleSpawner.StopSpawning();
        }

        if (hudController != null)
        {
            hudController.UpdateScore(0, highScore);
            hudController.ShowStartPrompt();
        }
    }

    private void CheckStartInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    private void StartNewRun()
    {
        isWaitingToStart = false;
        isGameOver = false;
        rawScore = 0f;
        currentScore = 0;
        speedMultiplier = 1f;

        if (player != null)
        {
            player.ResetPlayer();
        }

        if (mapController != null)
        {
            mapController.SetSpeedMultiplier(1f);
            mapController.SetScrolling(true);
        }

        if (dayNightCycle != null)
        {
            dayNightCycle.ResetToDayImmediate();
        }

        if (obstacleSpawner != null)
        {
            obstacleSpawner.ResetSpawner(baseGroundSpeed);
        }

        if (hudController != null)
        {
            hudController.ShowPlayingHUD();
            hudController.UpdateScore(0, highScore);
        }
    }

    private void HandlePlayerJumped()
    {
        if (audioManager != null)
        {
            audioManager.PlayJump();
        }
    }

    private void HandlePlayerHitHazard()
    {
        TriggerGameOver();
    }

    private void CheckRestartHotkey()
    {
        if (Time.unscaledTime - gameOverTime < restartInputDelay)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.rKey.wasPressedThisFrame)
        {
            if (audioManager != null)
            {
                audioManager.PlayTap();
            }

            RestartGame();
        }
    }
}
