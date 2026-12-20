using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class BossController : MonoBehaviour
{
    [Header("Zona de combate")]
    [SerializeField] ZonaCombate zonaBoss;

    [Header("Configuración del combate")]
    [SerializeField] bool recuperarVidaAlSalir = true;
    [SerializeField] bool volverAlOrigen = true;

    [Header("Evento de victoria")]
    [SerializeField] UnityEvent alDerrotarBoss = new UnityEvent();

    private EnemyNavigator enemyNavigator;
    private EnemyHealth enemyHealth;
    private NavMeshAgent agent;
    private Animator animator;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private bool combateActivo = false;
    private bool bossDerrotado = false;

    void Awake()
    {
        enemyNavigator = GetComponent<EnemyNavigator>();
        enemyHealth = GetComponent<EnemyHealth>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // Guardar posición y rotación originales
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;

        if (enemyNavigator != null)
            enemyNavigator.enabled = false;
    }

    void Update()
    {
        if (bossDerrotado || enemyHealth == null)
            return;

        // Comprobar si el boss ha muerto
        if (enemyHealth.IsDead)
        {
            DerrotarBoss();
            return;
        }

        if (zonaBoss == null)
            return;

        // Iniciar combate al entrar
        if (zonaBoss.jugadorDentro && !combateActivo)
        {
            IniciarCombate();
        }

        // Reiniciar combate al salir
        else if (!zonaBoss.jugadorDentro && combateActivo)
        {
            ReiniciarCombate();
        }
    }

    void IniciarCombate()
    {
        combateActivo = true;

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            agent.isStopped = false;

        if (enemyNavigator != null)
            enemyNavigator.enabled = true;

        Debug.Log("Combate contra el boss iniciado");
    }

    void ReiniciarCombate()
    {
        combateActivo = false;

        // Desactivar inteligencia artificial
        if (enemyNavigator != null)
            enemyNavigator.enabled = false;

        // Detener movimiento
        if (agent != null && agent.isActiveAndEnabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            // Devolver al boss a su posición inicial
            if (volverAlOrigen)
            {
                if (agent.Warp(posicionInicial))
                {
                    transform.rotation = rotacionInicial;

                    if (agent.isOnNavMesh)
                        agent.isStopped = true;
                }
                else
                {
                    Debug.LogWarning("No se pudo devolver el boss al origen");
                }
            }
        }

        // Restaurar vida
        if (recuperarVidaAlSalir)
            enemyHealth.ResetHealth();

        // Detener animaciones de combate
        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.ResetTrigger("Shoot");
        }

        Debug.Log("Combate contra el boss reiniciado");
    }

    void DerrotarBoss()
    {
        bossDerrotado = true;
        combateActivo = false;

        if (enemyNavigator != null)
            enemyNavigator.enabled = false;

        Debug.Log("Boss derrotado");

        // Ejecutar el evento de victoria una única vez
        alDerrotarBoss.Invoke();
    }
}
