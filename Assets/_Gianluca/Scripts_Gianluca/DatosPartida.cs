using UnityEngine;

// Guarda el progreso del jugador entre escenas
public class DatosPartida : MonoBehaviour
{
    public static DatosPartida instance;

    public bool hayDatos;
    public int nivelDanio;
    public int nivelCadencia;
    public int nivelArmadura;
    public int nivelMunicion;
    public int nivelVidaMaxima;
    public int monedas;

    // VIDA: guarda la vida restante del jugador
    // -1 indica que debe comenzar con la vida máxima
    public float vidaGuardada = -1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Guarda las mejoras, las monedas y la vida
    public void Guardar(PlayerUpgrades mejoras,
                        int monedasAGuardar,
                        float vidaAGuardar = -1f)
    {
        hayDatos = true;

        nivelDanio = mejoras.DamageLevel;
        nivelCadencia = mejoras.FireRateLevel;
        nivelArmadura = mejoras.ArmorLevel;
        nivelMunicion = mejoras.AmmoLevel;
        nivelVidaMaxima = mejoras.MaxHealthLevel;

        monedas = monedasAGuardar;

        // VIDA: guardar la vida restante
        vidaGuardada = vidaAGuardar;
    }
}
