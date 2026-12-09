using UnityEngine;
using UnityEngine.InputSystem;

public class Ship : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private AmmoSystem ammoSystem;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 10f;

    private Vector2 rawMovement;
    private bool mustShot = false;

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
            Debug.LogWarning("AmmoSystem no asignado en el Player");
            return;
        }

        if (!ammoSystem.TrySpendAmmo(1))
        {
            Debug.Log("Sin balas");
            return;
        }

        Instantiate(shotPrefab, firePoint.position, Quaternion.identity);
    }

    private void Update()
    {
        // Movimiento del jugador
        transform.position += (Vector3)(rawMovement * moveSpeed) * Time.deltaTime;

        // Disparo instanciando el prefab
        if (mustShot)
        {
            mustShot = false;
            TryShoot();
        }
    }

}