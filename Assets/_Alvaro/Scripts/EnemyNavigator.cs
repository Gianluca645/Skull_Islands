using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigator : MonoBehaviour
{
    NavMeshAgent agent;
    FirstPersonController player;

    [SerializeField]
    Animator animator;

    // Movimiento aleatorio
    public float changeTime = 4f;
    public float moveDistance = 5f;

    // Detección del jugador
    public float detectionRange = 10f;
    public float attackRange = 5f;

    // Disparos
    //public GameObject rocket;
    //public Transform RocketSpawnPoint;
    public float fireRate = 4f;

    // BALANCEO: daño configurable para cada enemigo
    [SerializeField]
    [Min(0)]
    private int damage = 25;

    private float timer;
    private float fireTimer;

    [SerializeField]
    BalaJugador bala;

    [SerializeField]
    public Transform RocketSpawnPoint;

    [SerializeField]
    AudioClip sonidoDisparo;
    AudioSource audioSource;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        player = FindAnyObjectByType<FirstPersonController>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        timer = changeTime;

        agent.stoppingDistance = attackRange - 0.5f;
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        fireTimer += Time.deltaTime;

        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);

            if (distance <= detectionRange)
            {
                if (distance <= attackRange)
                {
                    Atacar();
                }
                else
                {
                    Perseguir();
                }
            }
            else
            {
                Patrullar();
            }
        }
        else
        {
            Patrullar();
        }

        animator.SetBool("IsWalking", agent.velocity.sqrMagnitude > 0.05f);
    }

    void Patrullar()
    {
        agent.isStopped = false;

        timer += Time.deltaTime;

        if (timer >= changeTime)
        {
            timer = 0f;
            MoveRandomly();
        }
    }

    void Perseguir()
    {
        agent.isStopped = false;
        agent.SetDestination(player.transform.position);
        animator.SetBool("IsWalking", true);

        timer = changeTime;
    }

    void Disparar()
    {
        animator.SetTrigger("Shoot");
        audioSource.PlayOneShot(sonidoDisparo);

        Vector3 objetivo = player.transform.position + Vector3.up;

        Vector3 direccion = objetivo - RocketSpawnPoint.position;

        BalaJugador nuevaBala = Instantiate(
            bala,
            RocketSpawnPoint.position,
            Quaternion.LookRotation(direccion)
        );
        nuevaBala.esDelEnemigo = true;

        // BALANCEO: asignar el daño correspondiente a este enemigo
        nuevaBala.SetEnemyDamage(damage); // para que no haga daño a otros enemigos
    }

    void Atacar()
    {
        agent.isStopped = true;

        MirarAlJugador();

        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;
            Disparar();
        }
    }

    void MirarAlJugador()
    {
        Vector3 objetivo = player.transform.position;
        objetivo.y = transform.position.y;

        transform.LookAt(objetivo);
    }

    void MoveRandomly()
    {
        Vector2 direction = Random.insideUnitCircle.normalized;

        Vector3 target =
            transform.position + new Vector3(direction.x, 0, direction.y) * moveDistance;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 3f, agent.areaMask))
        {
            NavMeshPath path = new NavMeshPath();

            if (
                agent.CalculatePath(hit.position, path)
                && path.status == NavMeshPathStatus.PathComplete
            )
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    /*
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }*/
}
