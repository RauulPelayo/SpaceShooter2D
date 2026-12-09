using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreSystem : MonoBehaviour
{
    [Header("Puntuación y progreso")]
    [SerializeField] private int pointsPerEnemy = 100;
    [SerializeField] private int pointsToNextLevel = 2000;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Canvas / Panel de aviso al llegar a la meta")]
    [SerializeField] private GameObject levelReadyPanel;
    [SerializeField] private TextMeshProUGUI levelReadyMessageText;
    [SerializeField] private bool pauseGameWhenReady = true;

    [Header("Siguiente nivel")]
    [SerializeField] private string nextLevelSceneName = "Level2";
    [SerializeField] private bool useBuildIndexInstead = false;

    private bool levelPromptShown;

    public int CurrentScore { get; private set; }

    private void Start()
    {
        Time.timeScale = 1f;
        CurrentScore = 0;

        if (levelReadyPanel != null)
        {
            levelReadyPanel.SetActive(false);
        }

        UpdateScoreUI();
    }

    public void AddEnemyScore(int customPoints = -1)
    {
        if (levelPromptShown)
        {
            return;
        }

        int pointsToAdd = customPoints >= 0 ? customPoints : pointsPerEnemy;
        CurrentScore += pointsToAdd;
        UpdateScoreUI();

        if (CurrentScore >= pointsToNextLevel)
        {
            ShowLevelReadyPrompt();
        }
    }

    private void ShowLevelReadyPrompt()
    {
        levelPromptShown = true;

        if (levelReadyMessageText != null)
        {
            levelReadyMessageText.text = $"¡{pointsToNextLevel} puntos alcanzados!\nYa puedes ir al Nivel 2";
        }

        if (levelReadyPanel != null)
        {
            levelReadyPanel.SetActive(true);
        }

        if (pauseGameWhenReady)
        {
            Time.timeScale = 0f;
        }
    }

    // Conecta este método al OnClick() del botón "Ir al Nivel 2"
    public void GoToNextLevel()
    {
        Time.timeScale = 1f;

        if (useBuildIndexInstead)
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;

            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                Debug.LogWarning("No hay más escenas en Build Settings después del índice " + currentIndex);
            }
            return;
        }

        if (!string.IsNullOrWhiteSpace(nextLevelSceneName))
        {
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            Debug.LogWarning("Asigna 'Next Level Scene Name' en el Inspector de ScoreSystem.");
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + CurrentScore + " / " + pointsToNextLevel;
        }
    }
}