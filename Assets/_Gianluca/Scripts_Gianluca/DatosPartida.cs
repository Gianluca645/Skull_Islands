using UnityEngine;

// Guarda el progreso del jugador entre escenas: niveles de mejora y monedas
// y así no se borra al cargar el siguiente nivel ni al reiniciar el nivel.
public class DatosPartida : MonoBehaviour
{
    public static DatosPartida instance;   // Singleton, solo puede haber una instancia de esta clase. Unity destruye cada objeto asi que ve que si uno existe, se destruye y sino se asigna instance 

    public bool hayDatos;                  // está a false hasta que se guarda algo por primera vez
    public int nivelDanio;
    public int nivelCadencia;
    public int nivelArmadura;
    public int nivelMunicion;
    public int monedas;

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

    // Esto guarda las mejoras actuales y las monedas que se quieran conservar
    public void Guardar(PlayerUpgrades mejoras, int monedasAGuardar)
    {
        hayDatos = true;
        nivelDanio = mejoras.DamageLevel;
        nivelCadencia = mejoras.FireRateLevel;
        nivelArmadura = mejoras.ArmorLevel;
        nivelMunicion = mejoras.AmmoLevel;
        monedas = monedasAGuardar;
    }
}
