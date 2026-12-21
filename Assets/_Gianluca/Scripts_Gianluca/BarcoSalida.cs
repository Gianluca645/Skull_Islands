using UnityEngine;

// Usa OnTriggerEnter en vez de OnCollisionEnter, porque el jugador de Starter Assets
// se mueve con un CharacterController y no genera OnCollisionEnter.
public class BarcoSalida : MonoBehaviour
{
    public bool tieneTesoro;                          // pone a true TesoroPicker
    [SerializeField] GameObject mensajeFaltaTesoro;   // panel "Te falta el tesoro"

    void Start()
    {
        if (mensajeFaltaTesoro) mensajeFaltaTesoro.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (tieneTesoro)
        {
            // Guardo las mejoras y monedas para el siguiente nivel
            ProgresoJugador progreso = other.GetComponentInParent<ProgresoJugador>();
            if (progreso) progreso.GuardarAlSalir();

            LevelController levelController = FindAnyObjectByType<LevelController>();
            if (levelController) levelController.LoadNextLevel();   // Carga el siguiente nivel
        }
        else
        {
            Debug.Log("TE FALTA EL TESORO");
            if (mensajeFaltaTesoro) mensajeFaltaTesoro.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && mensajeFaltaTesoro) mensajeFaltaTesoro.SetActive(false);
    }
}
