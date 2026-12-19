
/*using StarterAssets;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class BotController : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    FirstPersonController player;

    Rigidbody rb;

    [SerializeField]
    float speed = 5f;

    public NavMeshAgent agent;

    public float changeTime = 4f;
    public float moveDistance = 5f;

    private float timer;




    void Start()
    {
        rb = GetComponent<Rigidbody>();

        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = FindAnyObjectByType<FirstPersonController>();

        // Configurar movimiento
        agent.speed = speed;

        // Evitar conflictos entre Rigidbody y NavMeshAgent
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        // Inicializar animaciones
        animator.SetBool("IsWalking", false);
        animator.SetTrigger("Hello");

        timer = changeTime;
    }





    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        // Comprobar si el bot está caminando
        bool walking = agent.velocity.sqrMagnitude > 0.05f;

        animator.SetBool("IsWalking", walking);

        // Cambiar dirección periódicamente
        timer += Time.deltaTime;

        if (timer >= changeTime)
        {
            timer = 0f;
            MoveRandomly();
        }
    }

    void MoveRandomly()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;

        Vector3 target = transform.position +
            new Vector3(direction.x, 0, direction.y) * moveDistance;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            target,
            out hit,
            3f,
            agent.areaMask))
        {
            NavMeshPath path = new NavMeshPath();

            if (agent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                agent.SetDestination(hit.position);
            }
        }
    }




    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MirarAlJugador();
            animator.SetTrigger("Hello");
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Sueloo");
        }
    }

    void MirarAlJugador()
    {
        Vector3 objetivo = player.transform.position;
        objetivo.y = transform.position.y;
        transform.LookAt(objetivo);
    }
}*/



using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class BotController : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    FirstPersonController player;

    Rigidbody rb;

    [SerializeField]
    float speed = 5f;

    public NavMeshAgent agent;

    public float changeTime = 4f;
    public float moveDistance = 5f;

    private float timer;
    private bool playerDetected = false;

    bool run = false;

    [SerializeField]
    float runSpeed = 8f;



    void Start()
    {
        rb = GetComponent<Rigidbody>();

        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();

        // Configurar movimiento
        agent.speed = speed;

        // Configurar Rigidbody
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // El movimiento lo controla el NavMeshAgent
        animator.applyRootMotion = false;

        // Inicializar animaciones
        animator.SetBool("IsWalking", false);
        animator.ResetTrigger("Hello");

        timer = changeTime;
    }


    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        // Si el jugador está cerca
        if (playerDetected && player != null)
        {
            MirarAlJugador();

            animator.SetBool("IsWalking", false);

            return;
        }

        // Comprobar si está caminando
        bool walking = agent.velocity.sqrMagnitude > 0.05f;

        animator.SetBool("IsWalking", walking);

        // Cambiar dirección periódicamente
        timer += Time.deltaTime;

        if (timer >= changeTime)
        {
            timer = 0f;
            MoveRandomly();
        }

        if (run)
            return;
    }


    void MoveRandomly()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;

        Vector3 target = transform.position +
            new Vector3(direction.x, 0, direction.y)
            * moveDistance;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            target,
            out hit,
            3f,
            agent.areaMask))
        {
            NavMeshPath path = new NavMeshPath();

            if (agent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                agent.SetDestination(hit.position);
            }
        }
    }


    // Detectar al jugador
    void OnTriggerEnter(Collider other)
    {
        FirstPersonController detectedPlayer =
            other.GetComponentInParent<FirstPersonController>();

        if (detectedPlayer == null || playerDetected)
            return;

        Debug.Log("Jugador detectado");

        player = detectedPlayer;
        playerDetected = true;

        // Detener al bot
        agent.isStopped = true;
        agent.ResetPath();

        // Evitar que el agente controle el giro
        agent.updateRotation = false;

        animator.SetBool("IsWalking", false);

        // Saludar
        animator.ResetTrigger("Hello");
        animator.SetTrigger("Hello");



    }


    // Detectar cuando el jugador se marcha
    void OnTriggerExit(Collider other)
    {
        FirstPersonController detectedPlayer =
            other.GetComponentInParent<FirstPersonController>();

        if (detectedPlayer == null || detectedPlayer != player)
            return;

        Debug.Log("Jugador fuera de la zona");

        playerDetected = false;
        player = null;

        // Recuperar el control del movimiento
        agent.updateRotation = true;
        agent.isStopped = false;

        timer = changeTime;
    }


    // Mirar al jugador
    void MirarAlJugador()
    {
        Vector3 direction =
            player.transform.position - transform.position;

        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                360f * Time.deltaTime
            );
        }
    }

    public void Huir()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<FirstPersonController>();
        }

        if (player == null || agent == null || !agent.isOnNavMesh)
            return;

        run = true;
        playerDetected = false;

        agent.isStopped = false;
        agent.updateRotation = true;
        agent.speed = runSpeed;

        animator.ResetTrigger("Hello");
        animator.SetBool("IsWalking", false);
        animator.SetBool("run", true);

        // Dirección contraria al jugador
        Vector3 directionRun = transform.position - player.transform.position;

        directionRun.y = 0;
        directionRun.Normalize();

        // Calcular destino de huida
        Vector3 target = transform.position + directionRun * 15f;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 3f, agent.areaMask))
        {
            agent.SetDestination(hit.position);
        }
    }




}

