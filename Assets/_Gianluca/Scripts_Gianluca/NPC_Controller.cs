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

    [SerializeField] GameObject panelDialogo;         // El canvas con las opciones

    [SerializeField] float umbral_deteccion = 8f;     // A partir de aquí viene hacia mí
    [SerializeField] float umbral_interaccion = 2.5f; // A partir de aquí interactúa

    //////// Zona de Isla ////////////////////////
    [SerializeField] float radio_isla = 12f;          // Radio alrededor de la posición inicial
    [SerializeField] Transform puntoHuida;           // Objeto vacío en mi isla al que se va
    //////////////////////////////////////////////
    [SerializeField] float tiempo_descanso = 8f;      // Segundos que ignora al jugador al llegar

    [SerializeField] float duracion_baile = 5.05f;   // Duración del Hip Hop Dancing
    [SerializeField] float fuerza_salto = 5f;     // Velocidad hacia arriba al saltar
    [SerializeField] float gravedad = -12f;       // Lo que le tira hacia abajo
    [SerializeField] float duracion_impulso = 0.5f;   // Duración del clip Jumping, coger impulso


    NavMeshAgent _navMeshAgent;
    Animator _animator;
    FirstPersonController _player;   // El jugador (Starter Assets, primera persona)

    Vector3 posicionInicial;   // Centro de la "zona" del NPC
    bool seVa;                 // true = criterio de walk_away activo
    float descanso;            // Tiempo de descanso que queda

    bool enConversacion;

    float baile;          // Tiempo de baile que queda
    bool saltando;        // true = está en el aire
    float velocidadY;     // Velocidad vertical del salto
    float alturaSuelo;    // baseOffset normal del agente. baseOffset es es la altura del NavMeshAgent. Lo subo y bajo
    float impulso;        // Tiempo de impulso que queda

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        _player = FindAnyObjectByType<FirstPersonController>(); 
        posicionInicial = transform.position;
        panelDialogo.SetActive(false);
        alturaSuelo = _navMeshAgent.baseOffset;
    }

    void Update()
    {
        if (!_player) return;

        // JUMP, coge impulso //
        if (impulso > 0)
        {
            impulso -= Time.deltaTime;
            if (impulso <= 0)                          // Salta
            {
                saltando = true;
                velocidadY = fuerza_salto;
                _animator.SetBool("EnSuelo", false);   // Ya no toca el suelo, in_air
            }
            return;
        }

        // IN_AIR //
        if (saltando)
        {
            velocidadY += gravedad * Time.deltaTime;                    // La gravedad lo frena
            _navMeshAgent.baseOffset += velocidadY * Time.deltaTime;    // Sube y baja el modelo

            if (_navMeshAgent.baseOffset <= alturaSuelo)                // Ha tocado el suelo
            {
                _navMeshAgent.baseOffset = alturaSuelo;
                saltando = false;
                _animator.SetBool("EnSuelo", true);                     // in_air -> land
            }
            return;
        }

        // BAILE //
        if (baile > 0)
        {
            baile -= Time.deltaTime;
            Parar();
            return;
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

    // Activa el criterio de walk_away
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
        panelDialogo.SetActive(interact); // El canvas se esconde hasta que esté en el estado de interact
        enConversacion = interact;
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

    public void ElegirOpcion(int opcion)
    {
        if (!enConversacion || impulso > 0 || saltando || baile > 0) return;   // Solo está hablando o ocupado haciendo algo

        switch (opcion)
        {
            case 1: Saltar(); break;
            case 2: Bailar(); break;
            case 3: Despedirse(); break;   // walk_away
        }
    }

    void Saltar()
    {
        impulso = duracion_impulso;
        _animator.Play("jump", 0, 0f);      // lanza una animación desde código
    }

    void Bailar()
    {
        baile = duracion_baile;
        _animator.Play("Baile", 0, 0f);
    }
}
