using UnityEngine;
using UnityEngine.InputSystem;

public class Ship : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private AmmoSystem ammoSystem;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField][Range(0.8f, 1.2f)] private float pitchMin = 0.95f;
    [SerializeField][Range(0.8f, 1.2f)] private float pitchMax = 1.05f;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Header("Bomba")]
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private Transform bombDropPoint;
    [SerializeField] private float bombCooldown = 7.5f;

    private bool mustDropBomb = false;
    private float nextBombTime = 0f;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 10f;

    private Vector2 rawMovement;
    private bool mustShot = false;

    private void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        if (move != null && move.action != null)
        {
            move.action.Enable();
            move.action.started += OnMove;
            move.action.performed += OnMove;
            move.action.canceled += OnMove;
        }

        if (shot != null && shot.action != null)
        {
            shot.action.Enable();
            shot.action.started += OnShot;
        }

        if (bomb != null && bomb.action != null)
        {
            bomb.action.Enable();
            bomb.action.started += OnBomb;
        }
    }

    private void OnDisable()
    {
        if (move != null && move.action != null)
        {
            move.action.started -= OnMove;
            move.action.performed -= OnMove;
            move.action.canceled -= OnMove;
            move.action.Disable();
        }

        if (shot != null && shot.action != null)
        {
            shot.action.started -= OnShot;
            shot.action.Disable();
        }

        if (bomb != null && bomb.action != null)
        {
            bomb.action.started -= OnBomb;
            bomb.action.Disable();
        }
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    private void TryShoot()
    {
        if (ammoSystem == null)
        {
            return;
        }

        if (!ammoSystem.TrySpendAmmo(1))
        {
            return;
        }

        if (shotPrefab != null && firePoint != null)
        {
            Instantiate(shotPrefab, firePoint.position, Quaternion.identity);
            PlayShootSound();
        }
    }

    private void PlayShootSound()
    {
        if (sfxSource != null && shootClip != null)
        {
            sfxSource.pitch = Random.Range(pitchMin, pitchMax);
            sfxSource.PlayOneShot(shootClip);
        }
    }

    private void Update()
    {
        transform.position += (Vector3)(rawMovement * moveSpeed) * Time.deltaTime;

        if (mustShot)
        {
            mustShot = false;
            TryShoot();
        }

        if (mustDropBomb)
        {
            mustDropBomb = false;
            TryDropBomb();
        }
    }

    private void OnBomb(InputAction.CallbackContext context)
    {
        mustDropBomb = true;
    }

    private void TryDropBomb()
    {
        if (Time.time < nextBombTime)
        {
            return;
        }

        if (bombPrefab == null)
        {
            return;
        }

        Vector3 dropPos = bombDropPoint != null ? bombDropPoint.position : transform.position;
        Instantiate(bombPrefab, dropPos, Quaternion.identity);
        nextBombTime = Time.time + bombCooldown;
    }
}