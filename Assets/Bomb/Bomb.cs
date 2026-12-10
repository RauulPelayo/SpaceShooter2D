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
        StartCoroutine(ExplodeRoutine());
    }

    private IEnumerator ExplodeRoutine()
    {
        yield return new WaitForSeconds(fuseTime);

        if (explosionFlashPrefab != null)
        {
            GameObject flash = Instantiate(explosionFlashPrefab, transform.position, Quaternion.identity);
            flash.transform.localScale = new Vector3(explosionBoxSize.x, explosionBoxSize.y, 1f);
        }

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

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, explosionBoxSize);
    }
}