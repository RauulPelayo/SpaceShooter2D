using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreSystem : MonoBehaviour
{
    [Header("Puntuación y progreso")]
    [SerializeField] private int pointsPerEnemy = 100;
    [SerializeField] private int pointsToNextLevel = 2000;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Siguiente nivel")]
    [SerializeField] private string nextLevelSceneName = "Level2";
    [SerializeField] private bool useBuildIndexInstead = false;

    private bool levelTransitionTriggered;

    public int CurrentScore { get; private set; }

    private void Start()
    {
        CurrentScore = 0;
        UpdateScoreUI();
    }

    public void AddEnemyScore(int customPoints = -1)
    {
        if (levelTransitionTriggered)
        {
            return;
        }

        int pointsToAdd = customPoints >= 0 ? customPoints : pointsPerEnemy;
        CurrentScore += pointsToAdd;
        UpdateScoreUI();

        if (CurrentScore >= pointsToNextLevel)
        {
            levelTransitionTriggered = true;
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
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