using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject winPanel;        // Sadece son levelda: "Oyunu Tamamladiniz" paneli
    [SerializeField] private float nextLevelDelay = 2f;  // Son obje toplandiktan sonra bekleme suresi (sn)

    private int score;
    private int totalCollectibles;
    private bool levelFinished;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f; // Oyun onceden durdurulduysa tekrar baslat

        if (winPanel != null)
            winPanel.SetActive(false);

        // Sahnedeki toplanabilir obje sayisini otomatik say
        totalCollectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();

        if (score >= totalCollectibles && !levelFinished)
        {
            levelFinished = true;

            if (IsLastLevel())
                Invoke(nameof(ShowWinScreen), nextLevelDelay);
            else
                Invoke(nameof(LoadNextLevel), nextLevelDelay);
        }
    }

    private bool IsLastLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        return nextIndex >= SceneManager.sceneCountInBuildSettings;
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void ShowWinScreen()
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f; // Oyunu durdur
    }

    // Tekrar Oyna butonunun OnClick olayina baglanacak
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Level1
    }

    private void UpdateUI()
    {
        if (score >= totalCollectibles)
            scoreText.text = "Level tamamlandi!";
        else
            scoreText.text = "Skor: " + score + " / " + totalCollectibles;
    }
}
