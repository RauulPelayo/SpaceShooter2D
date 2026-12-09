using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float lifeTime = 10f;

    [SerializeField] private GameObject enemyShotPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 1.5f;
    [Header("Puntuación")]
    [SerializeField] private int scoreValue = 100;

    private float fireTimer = 0f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * speed;

        if (enemyShotPrefab == null)
        {
            return;
        }

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            Shoot();
        }
    }

    private void Shoot()
    {
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        Instantiate(enemyShotPrefab, spawnPosition, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Shot playerShot = collision.GetComponent<Shot>();
        if (playerShot != null)
        {
            ScoreSystem scoreSystem = FindFirstObjectByType<ScoreSystem>();
            if (scoreSystem != null)
            {
                scoreSystem.AddEnemyScore(scoreValue);
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Player"))
        {
            GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();
            if (gameOverUI != null)
            {
                gameOverUI.ShowGameOver();
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}