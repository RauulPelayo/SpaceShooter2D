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

    [Header("Sonido de explosión")]
    [SerializeField] private AudioClip explosionClip;
    [SerializeField][Range(0f, 1f)] private float explosionVolume = 0.8f;
    [SerializeField][Range(0.8f, 1.2f)] private float pitchMin = 0.9f;
    [SerializeField][Range(0.8f, 1.2f)] private float pitchMax = 1.1f;

    private float fireTimer = 0f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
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

            PlayExplosionSound();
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

            PlayExplosionSound();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }

    private void PlayExplosionSound()
    {
        if (explosionClip == null)
        {
            return;
        }

        GameObject tempAudio = new GameObject("ExplosionAudio");
        tempAudio.transform.position = transform.position;

        AudioSource source = tempAudio.AddComponent<AudioSource>();
        source.clip = explosionClip;
        source.volume = explosionVolume;
        source.pitch = Random.Range(pitchMin, pitchMax);
        source.spatialBlend = 0f;
        source.Play();

        Destroy(tempAudio, explosionClip.length / Mathf.Abs(source.pitch) + 0.1f);
    }
}