using UnityEngine;

public class AmmoPowerUp : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 20;
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float lifeTime = 12f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * fallSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        AmmoSystem ammoSystem = FindFirstObjectByType<AmmoSystem>();
        if (ammoSystem != null)
        {
            ammoSystem.AddAmmo(ammoAmount);
        }

        Destroy(gameObject);
    }
}