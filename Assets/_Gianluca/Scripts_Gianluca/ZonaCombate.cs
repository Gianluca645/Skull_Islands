using UnityEngine;


// Sabe si el jugador está dentro ( OnTriggerEnter / OnTriggerExit)
// y si un punto (por ejemplo, un enemigo) está dentro de la zona.
public class ZonaCombate : MonoBehaviour
{
    public bool jugadorDentro;
    private Collider _zona;

    void Awake()
    {
        _zona = GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) jugadorDentro = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) jugadorDentro = false;
    }

    // Para saber si esta "este punto" está dentro de la zona o no
    public bool Contiene(Vector3 punto)
    {
        return _zona.bounds.Contains(punto + Vector3.up);
    }
}