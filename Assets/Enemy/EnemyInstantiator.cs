using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform bottomRight;
    [SerializeField] private float spawnInterval = 2f;

    private void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    private IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (enemyPrefab == null || topLeft == null || bottomRight == null)
            {
                continue;
            }

            float randX = UnityEngine.Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = UnityEngine.Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);
            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }
    }
}