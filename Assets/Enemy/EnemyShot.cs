using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    [SerializeField] private float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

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