
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class BotController : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    PlayerInput player;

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
        player = FindAnyObjectByType<PlayerInput>();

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
            transform.LookAt(player.transform.position);
            animator.SetBool("Hello", true);
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Sueloo");
        }
    }
}
