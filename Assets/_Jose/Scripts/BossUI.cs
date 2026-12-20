using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossUI : MonoBehaviour
{
    [Header("Configuración del Boss")]
    [SerializeField] string bossName = "Rey de las Almas";
    [SerializeField] EnemyHealth bossHealth;
    [SerializeField] ZonaCombate bossZone;

    [Header("Referencias de la interfaz")]
    [SerializeField] GameObject bossPanel;
    [SerializeField] TMP_Text bossNameText;
    [SerializeField] TMP_Text bossHealthText;
    [SerializeField] Slider bossHealthBar;

    private float lastHealth = -1f;

    void Start()
    {
        if (bossPanel == null || bossNameText == null ||
            bossHealthText == null || bossHealthBar == null)
        {
            Debug.LogError("BossUI: Faltan referencias de la interfaz.");
            enabled = false;
            return;
        }

        // Ocultar la interfaz al comenzar
        bossPanel.SetActive(false);

        if (bossHealth == null || bossZone == null)
        {
            Debug.LogError("BossUI: Falta asignar el boss o su zona.");
            enabled = false;
            return;
        }

        // Configurar nombre y vida máxima
        bossNameText.text = bossName;

        bossHealthBar.minValue = 0;
        bossHealthBar.maxValue = bossHealth.MaxHealth;

        ActualizarVida();
    }

    void LateUpdate()
    {
        // Ocultar la interfaz si el boss ha muerto
        if (bossHealth == null || bossHealth.IsDead)
        {
            bossPanel.SetActive(false);
            return;
        }

        // Mostrar únicamente durante el combate
        bool mostrar = bossZone != null && bossZone.jugadorDentro;

        if (bossPanel.activeSelf != mostrar)
        {
            bossPanel.SetActive(mostrar);
        }

        if (!mostrar)
            return;

        // Actualizar únicamente cuando cambia la vida
        if (lastHealth != bossHealth.CurrentHealth)
        {
            ActualizarVida();
        }
    }

    void ActualizarVida()
    {
        lastHealth = bossHealth.CurrentHealth;

        bossHealthBar.value = bossHealth.CurrentHealth;

        bossHealthText.text =
            Mathf.CeilToInt(bossHealth.CurrentHealth) + " / " +
            Mathf.CeilToInt(bossHealth.MaxHealth);
    }
}
