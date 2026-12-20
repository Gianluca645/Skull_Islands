using UnityEngine;

public class ZonaCombate : MonoBehaviour
{
    public bool jugadorDentro;

    private Collider[] _zonas;
    private int collidersDentro = 0;

    void Awake()
    {
        _zonas = GetComponents<Collider>();
        jugadorDentro = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            collidersDentro++;
            jugadorDentro = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            collidersDentro = Mathf.Max(0, collidersDentro - 1);

            if (collidersDentro == 0)
            {
                jugadorDentro = false;
            }
        }
    }

    // Comprueba si un punto está dentro de cualquiera
    // de los colliders de la zona de combate.
    public bool Contiene(Vector3 punto)
    {
        Vector3 posicion = punto + Vector3.up;

        foreach (Collider zona in _zonas)
        {
            if (!zona.enabled || !zona.isTrigger)
                continue;

            if (zona.ClosestPoint(posicion) == posicion)
            {
                return true;
            }
        }

        return false;
    }

    void OnDisable()
    {
        collidersDentro = 0;
        jugadorDentro = false;
    }
}