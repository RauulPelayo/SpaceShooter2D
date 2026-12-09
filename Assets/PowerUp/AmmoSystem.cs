using TMPro;
using UnityEngine;

public class AmmoSystem : MonoBehaviour
{
    [SerializeField] private int startingAmmo = 30;
    [SerializeField] private TextMeshProUGUI ammoText;

    public int CurrentAmmo { get; private set; }

    void Start()
    {
        CurrentAmmo = startingAmmo;
        UpdateAmmoUI();
    }

    public bool TrySpendAmmo(int amount = 1)
    {
        if (CurrentAmmo < amount)
        {
            return false;
        }

        CurrentAmmo -= amount;
        UpdateAmmoUI();
        return true;
    }

    public void AddAmmo(int amount)
    {
        CurrentAmmo += amount;
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = "Balas: " + CurrentAmmo;
        }
    }
}