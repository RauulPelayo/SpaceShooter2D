using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Power-Up")]
    [SerializeField] private GameObject ammoPowerUpPrefab;

    [Header("Tiempo entre apariciones")]
    [SerializeField] private float minSpawnInterval = 6f;
    [SerializeField] private float maxSpawnInterval = 12f;

    [Header("Límites (iguales que en enemigos)")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;
    [SerializeField] private float spawnYOffset = 0.5f;

    private float timer;

    private void Start()
    {
        if (ammoPowerUpPrefab == null || topLeft == null || bottomRight == null)
        {
            Debug.LogWarning("PowerUpSpawner: asigna ammoPowerUpPrefab, topLeft y bottomRight en el Inspector.");
        }

        SetNextSpawnTime();
    }

    private void Update()
    {
        if (ammoPowerUpPrefab == null || topLeft == null || bottomRight == null)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnPowerUp();
            SetNextSpawnTime();
        }
    }

    private void SpawnPowerUp()
    {
        float minX = Mathf.Min(topLeft.position.x, bottomRight.position.x);
        float maxX = Mathf.Max(topLeft.position.x, bottomRight.position.x);
        float topY = Mathf.Max(topLeft.position.y, bottomRight.position.y) + spawnYOffset;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(randomX, topY, 0f);

        Instantiate(ammoPowerUpPrefab, spawnPosition, Quaternion.identity);
        Debug.Log("Power-up spawneado en: " + spawnPosition);
    }

    private void SetNextSpawnTime()
    {
        timer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}