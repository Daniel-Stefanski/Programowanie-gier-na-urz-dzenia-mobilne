
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rozgrywka")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float damageCooldown = 1.5f;

    [Header("HUD")]
    [SerializeField] private TMP_Text collectedText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image[] hearts = new Image[3];
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Panele")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text finalTimeText;

    public bool CanPlay { get; private set; }

    private int lives;
    private int collected;
    private int totalResources = 18;

    private float elapsedTime;
    private float nextAllowedDamageTime;
    private bool finished;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;

        lives = startingLives;
        collected = 0;
        elapsedTime = 0f;
        finished = false;
        CanPlay = true;
    }

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        RefreshUI();
    }

    private void Update()
    {
        if (!CanPlay)
            return;

        elapsedTime += Time.deltaTime;
        RefreshTimer();
    }

    public void ConfigureTotalResources(int amount)
    {
        totalResources = Mathf.Max(0, amount);
        RefreshUI();
    }

    public void CollectResource()
    {
        if (!CanPlay)
            return;

        collected++;

        RefreshUI();

        if (totalResources > 0 &&
            collected >= totalResources)
        {
            WinGame();
        }
    }

    public void DamagePlayer()
    {
        if (!CanPlay || finished)
            return;

        if (Time.time < nextAllowedDamageTime)
            return;

        nextAllowedDamageTime =
            Time.time + damageCooldown;

        lives = Mathf.Max(0, lives - 1);

        RefreshUI();

        if (lives <= 0)
            LoseGame();
    }

    private void WinGame()
    {
        finished = true;
        CanPlay = false;

        if (finalTimeText != null)
            finalTimeText.text =
                "Twój czas: " + FormatTime(elapsedTime);

        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void LoseGame()
    {
        finished = true;
        CanPlay = false;

        if (losePanel != null)
            losePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void RefreshUI()
    {
        if (collectedText != null)
        {
            collectedText.text =
                "Zebrane: " + collected + "/" +
                totalResources;
        }

        if (hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null)
                    continue;

                hearts[i].sprite =
                    i < lives ? fullHeart : emptyHeart;
            }
        }

        RefreshTimer();
    }

    private void RefreshTimer()
    {
        if (timerText != null)
            timerText.text = FormatTime(elapsedTime);
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int remainingSeconds =
            Mathf.FloorToInt(seconds % 60f);

        return string.Format(
            "{0:00}:{1:00}",
            minutes,
            remainingSeconds
        );
    }

    public void PauseGame()
    {
        if (!CanPlay || finished)
            return;

        CanPlay = false;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (finished)
            return;

        Time.timeScale = 1f;
        CanPlay = true;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    // Licznik testowy — widoczny do czasu
    // podłączenia docelowego HUD.
    private void OnGUI()
    {
        if (collectedText != null)
            return;

        GUI.Box(
            new Rect(10, 10, 290, 100),
            "TEST ROZGRYWKI"
        );

        GUI.Label(
            new Rect(25, 36, 255, 25),
            "Zebrane: " + collected +
            "/" + totalResources
        );

        GUI.Label(
            new Rect(25, 58, 255, 25),
            "Zycia: " + lives +
            " | Czas: " + FormatTime(elapsedTime)
        );

        if (finished)
        {
            GUI.Box(
                new Rect(
                    Screen.width / 2f - 130,
                    Screen.height / 2f - 35,
                    260,
                    70
                ),
                lives <= 0
                    ? "PORAZKA"
                    : "WYGRANA!"
            );
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}