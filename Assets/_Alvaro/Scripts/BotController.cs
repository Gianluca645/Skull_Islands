using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using StarterAssets;
using System.Collections;

public class BotController : MonoBehaviour
{
    NavMeshAgent agent;
    FirstPersonController player;
    Animator animator;

    // Patrullaje
    public float changeTime = 4f;
    public float moveDistance = 5f;
    private float timer;
    private bool patrullando;

    // Velocidades
    public float walkSpeed = 2f;
    public float runSpeed = 5f;

    // Detección
    public float detectionRange = 10f;
    public float SpeakRange = 2f;

    // Huida
    public float fleeDistance = 15f;
    public float fleeTime = 6f;
    private float fleeTimer;
    private bool huyendo;

    // Burpee
    private bool haciendoBurpee;
    private bool ultimaAnimacion;
    private bool esperandoRespuesta;

    // Salto
    public float jumpHeight = 1f;
    public float jumpDuration = 0.8f;
    private bool saltando;

    // Menú
    [SerializeField]
    GameObject menuInteraccion;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = FindAnyObjectByType<FirstPersonController>();
        animator = GetComponentInChildren<Animator>();

        timer = 0f;

        animator.SetBool("Run", false);
        animator.SetBool("walk", false);
        animator.SetBool("jump", false);

        OcultarMenu();
    }


    void Update()
    {
        if (player == null || agent == null || !agent.isOnNavMesh)
            return;

        // Mientras huye
        if (huyendo)
        {
            fleeTimer -= Time.deltaTime;

            animator.SetBool("walk", false);

            animator.SetBool("Run",
                agent.velocity.sqrMagnitude > 0.05f);

            if (fleeTimer <= 0f)
            {
                huyendo = false;

                agent.ResetPath();

                animator.SetBool("Run", false);
            }

            return;
        }

        // Mientras realiza el burpee
        if (haciendoBurpee)
        {
            ComprobarBurpee();
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        // Esperar una nueva orden después del burpee
        if (esperandoRespuesta)
        {
            if (distance <= SpeakRange)
            {
                Hablar();
                return;
            }
            else if (distance <= detectionRange)
            {
                OcultarMenu();

                agent.isStopped = true;

                animator.SetBool("Run", false);
                animator.SetBool("walk", false);

                return;
            }
            else
            {
                esperandoRespuesta = false;
            }
        }

        // Comportamiento normal
        if (distance <= SpeakRange)
        {
            Hablar();
        }
        else if (distance <= detectionRange)
        {
            Perseguir();
        }
        else
        {
            Patrullar();
        }
    }


    void Patrullar()
    {
        OcultarMenu();

        if (!patrullando)
        {
            agent.ResetPath();
            timer = 0f;
            patrullando = true;
        }

        agent.isStopped = false;
        agent.updateRotation = true;
        agent.stoppingDistance = 0.1f;
        agent.speed = walkSpeed;

        timer += Time.deltaTime;

        if (timer >= changeTime)
        {
            timer = 0f;

            MoveRandomly();
        }

        animator.SetBool("Run", false);

        animator.SetBool("walk",
            agent.velocity.sqrMagnitude > 0.05f);
    }


    void Perseguir()
    {
        OcultarMenu();

        patrullando = false;

        agent.isStopped = false;
        agent.updateRotation = true;
        agent.speed = walkSpeed;

        agent.stoppingDistance =
            Mathf.Max(0f, SpeakRange - 0.1f);

        agent.SetDestination(player.transform.position);

        animator.SetBool("Run", false);
        animator.SetBool("walk", true);
    }


    void Hablar()
    {
        patrullando = false;

        agent.isStopped = true;
        agent.ResetPath();
        agent.updateRotation = false;

        MirarAlJugador();

        animator.SetBool("Run", false);
        animator.SetBool("walk", false);

        if (menuInteraccion == null)
            return;

        menuInteraccion.SetActive(true);

        if (Keyboard.current == null)
            return;

        // Pulsar 1 para hacer el burpee
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            HazBurpee();
        }

        // Pulsar 2 para que se vaya
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Huir();
        }
    }


    public void HazBurpee()
    {
        if (haciendoBurpee || huyendo)
            return;

        haciendoBurpee = true;
        ultimaAnimacion = false;
        esperandoRespuesta = false;

        agent.isStopped = true;
        agent.ResetPath();

        OcultarMenu();

        animator.SetBool("Run", false);
        animator.SetBool("walk", false);
        animator.SetBool("jump", true);
    }


    void ComprobarBurpee()
    {
        AnimatorStateInfo estado =
            animator.GetCurrentAnimatorStateInfo(0);

        // Desactivar jump para evitar que se repita
        if (estado.shortNameHash ==
            Animator.StringToHash("jump"))
        {
            animator.SetBool("jump", false);
        }

        // Saltar durante la última animación
        if (estado.shortNameHash ==
            Animator.StringToHash("4jump") &&
            !ultimaAnimacion)
        {
            ultimaAnimacion = true;

            StartCoroutine(Saltar());
        }

        // Finalización del burpee
        if (ultimaAnimacion &&
            estado.shortNameHash ==
            Animator.StringToHash("idle") &&
            !saltando)
        {
            haciendoBurpee = false;
            esperandoRespuesta = true;

            agent.isStopped = true;
            agent.ResetPath();

            animator.SetBool("Run", false);
            animator.SetBool("walk", false);
        }
    }


    IEnumerator Saltar()
    {
        saltando = true;

        // El NavMesh deja de controlar la posición
        agent.updatePosition = false;

        Vector3 startPos = transform.position;
        float tiempo = 0f;

        while (tiempo < jumpDuration)
        {
            tiempo += Time.deltaTime;

            float progreso =
                Mathf.Clamp01(tiempo / jumpDuration);

            float altura =
                Mathf.Sin(progreso * Mathf.PI) * jumpHeight;

            transform.position =
                startPos + Vector3.up * altura;

            yield return null;
        }

        transform.position = startPos;

        agent.nextPosition = startPos;
        agent.updatePosition = true;

        saltando = false;
    }
    public void Huir()
    {
        if (player == null || !agent.isOnNavMesh || haciendoBurpee)
            return;

        Vector3 direccion =
            transform.position - player.transform.position;

        direccion.y = 0f;
        direccion.Normalize();

        for (int angulo = -80; angulo <= 80; angulo += 20)
        {
            Vector3 direccionHuida =
                Quaternion.Euler(0, angulo, 0) * direccion;

            for (float distancia = fleeDistance;
                 distancia >= 1f; distancia--)
            {
                Vector3 target =
                    transform.position + direccionHuida * distancia;

                if (NavMesh.SamplePosition(
                    target, out NavMeshHit hit, 2f, agent.areaMask))
                {
                    NavMeshPath path = new NavMeshPath();

                    if (Vector3.Dot(hit.position - transform.position,
                        direccion) > 0.5f &&
                        agent.CalculatePath(hit.position, path) &&
                        path.status == NavMeshPathStatus.PathComplete &&
                        agent.SetPath(path))
                    {
                        huyendo = true;
                        esperandoRespuesta = false;
                        patrullando = false;
                        fleeTimer = fleeTime;

                        OcultarMenu();

                        agent.isStopped = false;
                        agent.updateRotation = true;
                        agent.speed = runSpeed;
                        agent.stoppingDistance = 0.1f;

                        animator.SetBool("walk", false);
                        animator.SetBool("Run", true);

                        return;
                    }
                }
            }
        }
    }


    void MirarAlJugador()
    {
        Vector3 objetivo = player.transform.position;

        objetivo.y = transform.position.y;

        if (Vector3.Distance(objetivo, transform.position) > 0.01f)
        {
            transform.LookAt(objetivo);
        }
    }


    void MoveRandomly()
    {
        Vector2 direction =
            Random.insideUnitCircle.normalized;

        Vector3 target = transform.position +
            new Vector3(direction.x, 0, direction.y)
            * moveDistance;

        if (NavMesh.SamplePosition(
            target, out NavMeshHit hit, 3f, agent.areaMask))
        {
            NavMeshPath path = new NavMeshPath();

            if (agent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                agent.SetDestination(hit.position);
            }
        }
    }


    void OcultarMenu()
    {
        if (menuInteraccion != null)
        {
            menuInteraccion.SetActive(false);
        }
    }
}