using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Espera y área cuadrada (Square)")]
    [SerializeField] private float fuseTime = 2f;
    [SerializeField] private Vector2 explosionBoxSize = new Vector2(6f, 6f);
    [SerializeField] private LayerMask enemyLayer;

    [Header("Destello de 1 frame y puntuación")]
    [SerializeField] private GameObject explosionFlashPrefab;
    [SerializeField] private int pointsPerEnemy = 100;

    private void Start()
    {
        // Se queda estática donde se deja y espera fuseTime segundos
        StartCoroutine(ExplodeRoutine());
    }

    private IEnumerator ExplodeRoutine()
    {
        yield return new WaitForSeconds(fuseTime);

        // 1. Instancia el destello de 1 frame ajustado al tamaño del square
        if (explosionFlashPrefab != null)
        {
            GameObject flash = Instantiate(explosionFlashPrefab, transform.position, Quaternion.identity);
            flash.transform.localScale = new Vector3(explosionBoxSize.x, explosionBoxSize.y, 1f);
        }

        // 2. Busca todas las naves dentro del área cuadrada centrada en la bomba
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, explosionBoxSize, 0f, enemyLayer);
        ScoreSystem scoreSystem = FindFirstObjectByType<ScoreSystem>();

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (scoreSystem != null)
                {
                    scoreSystem.AddEnemyScore(pointsPerEnemy);
                }

                Destroy(enemy.gameObject);
            }
        }

        // 3. Destruye la bomba
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, explosionBoxSize);
    }
}