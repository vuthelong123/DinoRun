using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Điều khiển giao diện HUD (Score, High Score) và màn hình Game Over (uGUI).
/// </summary>
public class GameHUDController : MonoBehaviour
{
    [Header("HUD trong lúc chơi")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private GameObject startPrompt;
    [SerializeField] private UnityEngine.UI.Button hudQuitButton;

    [Header("Màn hình Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private RectTransform gameOverCard;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalBestText;
    [SerializeField] private GameObject newBestBadge;
    [SerializeField] private UnityEngine.UI.Button restartButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;

    [Header("Hiệu ứng & Âm thanh (tùy chọn)")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip buttonClickSfx;

    public event Action OnRestartClicked;
    public event Action OnQuitClicked;

    private int lastMilestone;
    private float scorePulseTimer;
    private float cardPopTimer;
    private bool animateCardPop;

    private void Awake()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(HandleRestartClick);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(HandleQuitClick);
        }

        if (hudQuitButton != null)
        {
            hudQuitButton.onClick.AddListener(HandleQuitClick);
        }
    }

    private void OnDestroy()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(HandleRestartClick);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(HandleQuitClick);
        }

        if (hudQuitButton != null)
        {
            hudQuitButton.onClick.RemoveListener(HandleQuitClick);
        }
    }

    private void Update()
    {
        if (scorePulseTimer > 0f && scoreText != null)
        {
            scorePulseTimer = Mathf.Max(0f, scorePulseTimer - Time.unscaledDeltaTime);
            float t = scorePulseTimer / 0.22f;
            float scale = 1f + 0.18f * Mathf.Sin(t * Mathf.PI);
            scoreText.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        if (animateCardPop && gameOverCard != null)
        {
            cardPopTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(cardPopTimer / 0.18f);
            float easeOut = 1f - Mathf.Pow(1f - t, 3f);
            float scale = Mathf.Lerp(0.86f, 1f, easeOut);
            gameOverCard.localScale = new Vector3(scale, scale, 1f);
            if (t >= 1f)
            {
                animateCardPop = false;
            }
        }
    }

    public void UpdateScore(int score, int highScore)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString("D5");
            int milestone = score / 100;
            if (milestone > lastMilestone && score > 0)
            {
                lastMilestone = milestone;
                scorePulseTimer = 0.22f;
            }
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"BEST  {highScore:D5}";
        }
    }

    public void ShowStartPrompt()
    {
        if (startPrompt != null)
        {
            startPrompt.SetActive(true);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowPlayingHUD()
    {
        lastMilestone = 0;
        scorePulseTimer = 0f;
        if (scoreText != null)
        {
            scoreText.rectTransform.localScale = Vector3.one;
        }

        if (startPrompt != null)
        {
            startPrompt.SetActive(false);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver(int finalScore, int highScore, bool isNewBest)
    {
        if (startPrompt != null)
        {
            startPrompt.SetActive(false);
        }
        if (finalScoreText != null)
        {
            finalScoreText.text = finalScore.ToString("D5");
        }

        if (finalBestText != null)
        {
            finalBestText.text = highScore.ToString("D5");
        }

        if (newBestBadge != null)
        {
            newBestBadge.SetActive(isNewBest);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            cardPopTimer = 0f;
            animateCardPop = true;
            if (gameOverCard != null)
            {
                gameOverCard.localScale = new Vector3(0.86f, 0.86f, 1f);
            }
        }
    }

    private void HandleRestartClick()
    {
        PlayClickSfx();
        OnRestartClicked?.Invoke();
    }

    private void HandleQuitClick()
    {
        PlayClickSfx();
        OnQuitClicked?.Invoke();
    }

    private void PlayClickSfx()
    {
        if (uiAudioSource != null && buttonClickSfx != null)
        {
            uiAudioSource.PlayOneShot(buttonClickSfx);
        }
    }
}
