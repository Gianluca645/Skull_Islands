using UnityEngine;
using UnityEngine.AI;
using StarterAssets;

public class JoseMovimiento : MonoBehaviour
{
    [Header("Detección del jugador")]
    [SerializeField] float distanciaDeteccion = 8f;
    [SerializeField] float distanciaInteraccion = 2.5f;

    [Header("Movimiento")]
    [SerializeField] float velocidadCaminar = 1.5f;
    [SerializeField] float velocidadCorrer = 5f;
    [SerializeField] float velocidadRotacion = 5f;

    [Header("Huida")]
    [SerializeField] float distanciaEscucharDisparo = 12f;
    [SerializeField] float distanciaHuida = 10f;
    [SerializeField] float duracionHuida = 4f;

    private NavMeshAgent agent;
    private Animator animator;

    private FirstPersonController jugador;
    private DisparoJugador disparoJugador;

    private int balasAnteriores;
    private float tiempoHuida;

    // Estados del personaje
    private enum EstadoNPC
    {
        Idle = 0,
        WalkToPlayer = 1,
        InteractPlayer = 2,
        WalkAway = 3
    }

    private EstadoNPC estadoActual;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        jugador = FindAnyObjectByType<FirstPersonController>();
        disparoJugador = FindAnyObjectByType<DisparoJugador>();

        if (disparoJugador != null)
            balasAnteriores = disparoJugador.BalasActuales;

        // El personaje comienza en Idle
        estadoActual = EstadoNPC.Idle;
        animator.SetInteger("Estado", 0);

        agent.speed = velocidadCaminar;
    }

    void Update()
    {
        if (jugador == null || !agent.isOnNavMesh)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.transform.position
        );

        DetectarDisparo(distancia);

        // La huida tiene prioridad sobre los demás estados
        if (tiempoHuida > 0f)
        {
            tiempoHuida -= Time.deltaTime;

            Huir();

            return;
        }

        // Comprobar la distancia al jugador
        if (distancia < distanciaInteraccion)
        {
            Interactuar();
        }
        else if (distancia < distanciaDeteccion)
        {
            CaminarHaciaJugador();
        }
        else
        {
            Esperar();
        }
    }

    // Cambiar el estado del Animator
    void CambiarEstado(EstadoNPC nuevoEstado)
    {
        if (estadoActual == nuevoEstado)
            return;

        estadoActual = nuevoEstado;

        animator.SetInteger("Estado", (int)estadoActual);
    }

    // ESTADO 0: esperar
    void Esperar()
    {
        CambiarEstado(EstadoNPC.Idle);

        agent.isStopped = true;
        agent.ResetPath();
    }

    // ESTADO 1: caminar hacia el jugador
    void CaminarHaciaJugador()
    {
        CambiarEstado(EstadoNPC.WalkToPlayer);

        agent.isStopped = false;

        agent.speed = velocidadCaminar;

        agent.stoppingDistance = Mathf.Max(
            0f, distanciaInteraccion - 0.3f
        );

        agent.SetDestination(jugador.transform.position);
    }

    // ESTADO 2: interactuar con el jugador
    void Interactuar()
    {
        CambiarEstado(EstadoNPC.InteractPlayer);

        agent.isStopped = true;
        agent.ResetPath();

        MirarAlJugador();
    }

    // Girar suavemente hacia el jugador
    void MirarAlJugador()
    {
        Vector3 direccion =
            jugador.transform.position - transform.position;

        direccion.y = 0f;

        if (direccion.sqrMagnitude < 0.001f)
            return;

        Quaternion rotacionObjetivo =
            Quaternion.LookRotation(direccion);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacionObjetivo,
            velocidadRotacion * Time.deltaTime
        );
    }

    // Detectar si el jugador ha disparado cerca
    void DetectarDisparo(float distancia)
    {
        if (disparoJugador == null)
            return;

        int balasActuales = disparoJugador.BalasActuales;

        if (balasActuales < balasAnteriores &&
            distancia < distanciaEscucharDisparo)
        {
            tiempoHuida = duracionHuida;

            BuscarDestinoHuida();
        }

        balasAnteriores = balasActuales;
    }

    // ESTADO 3: huir del jugador
    void Huir()
    {
        CambiarEstado(EstadoNPC.WalkAway);

        agent.isStopped = false;
        agent.speed = velocidadCorrer;
        agent.stoppingDistance = 0.2f;

        // Buscar otro destino si ha llegado antes de tiempo
        if (!agent.pathPending &&
            (!agent.hasPath ||
            agent.remainingDistance <= 0.3f))
        {
            BuscarDestinoHuida();
        }
    }

    // Buscar un punto del NavMesh alejado del jugador
    void BuscarDestinoHuida()
    {
        Vector3 direccionHuida =
            transform.position - jugador.transform.position;

        direccionHuida.y = 0f;

        if (direccionHuida.sqrMagnitude < 0.001f)
            direccionHuida = -transform.forward;

        direccionHuida.Normalize();

        // Probar varias direcciones para evitar obstáculos
        float[] angulos = { 0f, 45f, -45f, 90f, -90f };

        NavMeshQueryFilter filtro = new NavMeshQueryFilter();

        filtro.agentTypeID = agent.agentTypeID;
        filtro.areaMask = agent.areaMask;

        foreach (float angulo in angulos)
        {
            Vector3 direccion =
                Quaternion.Euler(0f, angulo, 0f)
                * direccionHuida;

            Vector3 destino =
                transform.position + direccion * distanciaHuida;

            if (NavMesh.SamplePosition(
                destino, out NavMeshHit hit, 3f, filtro))
            {
                NavMeshPath ruta = new NavMeshPath();

                if (agent.CalculatePath(hit.position, ruta) &&
                    ruta.status == NavMeshPathStatus.PathComplete)
                {
                    agent.SetPath(ruta);
                    return;
                }
            }
        }

        // Evitar que siga caminando hacia el jugador
        // si no encuentra una ruta de huida
        agent.ResetPath();
    }

    // Mostrar las distancias en la vista Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, distanciaDeteccion
        );

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            transform.position, distanciaInteraccion
        );

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, distanciaEscucharDisparo
        );
    }
}