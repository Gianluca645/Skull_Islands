//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Slider slider;

    LevelController levelController;

    [SerializeField] GameObject bloodParticles;

    [SerializeField] float maxHealth = 100f;
    [SerializeField] float damage;

    private float currentHealth;

    // MEJORA: referencia a las mejoras del jugador
    private PlayerUpgrades _upgrades;

    // MEJORA: consultar la vida desde otros scripts
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    // MEJORA: comprobar si podemos curarnos
    public bool CanHeal =>
        currentHealth > 0 && currentHealth < maxHealth;

    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();

        _upgrades = GetComponentInParent<PlayerUpgrades>();

        currentHealth = maxHealth;

        if (slider != null)
            slider.maxValue = maxHealth;

        updateLiveBar();
    }

    void updateLiveBar()
    {
        if (slider != null)
            slider.value = currentHealth;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0 || damage <= 0)
            return;

        // MEJORA: obtener el porcentaje de defensa
        float defense = 0f;

        if (_upgrades != null)
        {
            defense = _upgrades.Defense;
        }

        // MEJORA: aplicar la reducción de daño
        float finalDamage = damage * (1f - defense);

        currentHealth -= finalDamage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        updateLiveBar();

        Debug.Log("Daño recibido: " + finalDamage);

        if (currentHealth <= 0)
        {
            Debug.Log("Jugador muerto");

            // REINICIO NIVEL
        }
    }

    // MEJORA: recuperar vida mediante botiquines
    public bool TryHeal(float amount)
    {
        if (!CanHeal || amount <= 0)
            return false;

        currentHealth += amount;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        updateLiveBar();

        Debug.Log("Vida actual: " + currentHealth);

        return true;
    }
}