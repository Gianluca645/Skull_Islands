using UnityEngine;

public class ZonaCombate : MonoBehaviour
{
    public bool jugadorDentro;

    private Collider[] _zonas;
    private int collidersDentro = 0;

    // Esto avisa en pantalla al entrar y al salir, lo enseña AvisoPantalla, en el Player UI (para que se actualice para todos,prefab)
    [SerializeField] string textoEntrar = "HAS ENTRADO EN LA HORDA";
    [SerializeField] string textoSalir = "ESTÁS FUERA DE LA ZONA HORDA";
    [SerializeField] float duracionAviso = 2.5f;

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
            if (collidersDentro == 1) MostrarAviso(textoEntrar);   // solo al entrar por primera vez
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
                MostrarAviso(textoSalir);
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

    // Esto busca el texto de avisos del jugador y le pide que enseñe el mensaje unos segundos
    void MostrarAviso(string texto)
    {
        AvisoPantalla aviso = FindAnyObjectByType<AvisoPantalla>();
        if (aviso) aviso.Mostrar(texto, duracionAviso);
    }

    void OnDisable()
    {
        collidersDentro = 0;
        jugadorDentro = false;
    }
}