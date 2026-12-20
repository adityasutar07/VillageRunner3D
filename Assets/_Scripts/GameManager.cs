using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform player;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI coinText;
    public GameObject gameOverPanel;
    public int coinCount = 0;

    private float startZ;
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
    }

    void Update()
    {
        if (isGameOver || player == null) return;

        float dist = Mathf.Max(0f, player.position.z - startZ);
        if (distanceText != null)
            distanceText.text = Mathf.FloorToInt(dist) + " m";
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;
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