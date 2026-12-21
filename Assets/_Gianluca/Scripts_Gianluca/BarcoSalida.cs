using UnityEngine;

// Usa OnTriggerEnter en vez de OnCollisionEnter, porque el jugador de Starter Assets
// se mueve con un CharacterController y no genera OnCollisionEnter.
public class BarcoSalida : MonoBehaviour
{
    public bool tieneTesoro; // pone a true TesoroPicker

    [SerializeField]
    string textoFalta = "¡TE FALTA EL TESORO, NO PUEDES HUIR AÚN!"; // aviso rojo (AvisoPantalla)

    [SerializeField]
    float duracionAviso = 3f;

    void Start() { }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (tieneTesoro)
        {
            // Guardo las mejoras y monedas para el siguiente nivel
            ProgresoJugador progreso = other.GetComponentInParent<ProgresoJugador>();
            if (progreso)
                progreso.GuardarAlSalir();

            LevelController levelController = FindAnyObjectByType<LevelController>();
            if (levelController)
                levelController.LoadNextLevel(); // Carga el siguiente nivel
        }
        else
        {
            Debug.Log("TE FALTA EL TESORO");

            AvisoPantalla aviso = FindAnyObjectByType<AvisoPantalla>();
            if (aviso)
                aviso.Mostrar(textoFalta, duracionAviso);
        }
    }
}
