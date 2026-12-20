using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject startPanel;
    private bool isGameStarted = false;
    public static GameManager Instance;

    public Transform player;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI highScoreText;
    public GameObject gameOverPanel;
    public int coinCount = 0;

    private float startZ;
    private float currentDistance = 0f;
    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (player != null) startZ = player.position.z;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (coinText != null) coinText.text = "Coins: 0";
        if (startPanel != null)
{
    startPanel.SetActive(true);
    isGameStarted = false;
    Time.timeScale = 0f;
}
else
{
    isGameStarted = true;
    Time.timeScale = 1f;
}
    }

    void Update()
    {
        if(!isGameStarted || isGameOver || player == null) return;

        currentDistance = Mathf.Max(0f, player.position.z - startZ);
        if (distanceText != null)
            distanceText.text = Mathf.FloorToInt(currentDistance) + " m";
    }
    public void StartGame()
{
    isGameStarted = true;
    if (startPanel != null) startPanel.SetActive(false);
    Time.timeScale = 1f;
}
    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        int distInt = Mathf.FloorToInt(currentDistance);
        int bestDist = PlayerPrefs.GetInt("BestDistance", 0);
        if (distInt > bestDist)
        {
            bestDist = distInt;
            PlayerPrefs.SetInt("BestDistance", bestDist);
        }

        int totalCoins = PlayerPrefs.GetInt("TotalCoins", 0) + coinCount;
        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        PlayerPrefs.Save();

        if (highScoreText != null)
            highScoreText.text = "Best: " + bestDist + " m  |  Total Coins: " + totalCoins;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddCoin()
    {
        coinCount++;
        if (coinText != null)
        {
            coinText.text = "Coins: " + coinCount;
        }
    }
}