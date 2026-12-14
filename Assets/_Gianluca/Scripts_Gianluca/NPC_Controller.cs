/*
"Zona de la isla": el NPC solo reacciona si el jugador está cerca de la posición
inicial del NPC (radioIsla). Así nunca se mete en el mar ni cruza a otras islas,
aunque la NavMesh siga por el fondo del mar.
*/

using UnityEngine;
using UnityEngine.AI;
using StarterAssets;  

public class NPC_Controller : MonoBehaviour
{
    [SerializeField] float umbral_deteccion = 8f;     // A partir de aquí viene hacia mí
    [SerializeField] float umbral_interaccion = 2.5f; // A partir de aquí interactúa

    //////// Zona de Isla ////////////////////////
    [SerializeField] float radio_isla = 12f;          // Radio alrededor de la posición inicial
    [SerializeField] Transform puntoHuida;           // Objeto vacío en mi isla al que se va
    //////////////////////////////////////////////
    [SerializeField] float tiempo_descanso = 8f;      // Segundos que ignora al jugador al llegar

    [SerializeField] bool probar_despedida;           // Marcar en Play para probar walk_away. Cuando tenga el menu de opciones esto lo quitaré

    NavMeshAgent _navMeshAgent;
    Animator _animator;
    FirstPersonController _player;   // El jugador (Starter Assets, primera persona)

    Vector3 posicionInicial;   // Centro de la "zona" del NPC
    bool seVa;                 // true = criterio de walk_away activo
    float descanso;            // Tiempo de descanso que queda

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        _player = FindAnyObjectByType<FirstPersonController>(); 
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!_player) return;

        // Botón de prueba temporal. Quiero meter un menu de opciones asi que lo quitare cuando meta eso
        if (probar_despedida)
        {
            probar_despedida = false;
            Despedirse();
        }

        // WALK_AWAY //
        // Mientras el criterio se cumpla (no ha llegado a su punto), no sale de aquí
        if (seVa)
        {
            _navMeshAgent.SetDestination(puntoHuida.position);
            CambiarEstado(false, false, true); // Cambiar el estado del walk_to_player, interact y walk_away

            if (Vector3.Distance(transform.position, puntoHuida.position) < _navMeshAgent.stoppingDistance + 0.5f)
            {
                seVa = false;               // El criterio deja de cumplirse
                descanso = tiempo_descanso;
            }
            return;
        }

        // DESCANSO (idle, ignora al jugador) //
        if (descanso > 0)
        {
            descanso -= Time.deltaTime;
            Parar();
            CambiarEstado(false, false, false);
            return;
        }

        // DISTANCIAS //
        float distanciaAlJugador = Vector3.Distance(transform.position, _player.transform.position);
        float distanciaJugadorAMiZona = Vector3.Distance(posicionInicial, _player.transform.position);
        bool jugadorEnMiIsla = distanciaJugadorAMiZona < radio_isla;

        if (jugadorEnMiIsla && distanciaAlJugador < umbral_interaccion)
        {
            // INTERACT_PLAYER //
            Parar();
            MirarAlJugador();
            CambiarEstado(false, true, false);
        }
        else if (jugadorEnMiIsla && distanciaAlJugador < umbral_deteccion)
        {
            // WALK_TO_PLAYER //
            _navMeshAgent.SetDestination(_player.transform.position);
            CambiarEstado(true, false, false);
        }
        else
        {
            // IDLE //
            Parar();
            CambiarEstado(false, false, false);
        }
    }

    // Activa el criterio de walk_away, luego quiero meter un botón que diga adiós para indicar que se vaya.
    public void Despedirse()
    {
        seVa = true;
    }

    // Cambio los parámetros del Animator //
    void CambiarEstado(bool walkToPlayer, bool interact, bool walkAway)
    {
        _animator.SetBool("WalkToPlayer", walkToPlayer);
        _animator.SetBool("Interact", interact);
        _animator.SetBool("WalkAway", walkAway);
    }

    // Se queda quieto, su destino pasa a ser donde ya está //
    void Parar()
    {
        _navMeshAgent.SetDestination(transform.position);
    }

    // Mira al jugador sin inclinarse hacia arriba/abajo //
    void MirarAlJugador()
    {
        Vector3 objetivo = _player.transform.position;
        objetivo.y = transform.position.y;
        transform.LookAt(objetivo);
    }
}
