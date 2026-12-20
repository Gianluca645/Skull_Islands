using UnityEngine;
using UnityEngine.AI;

public class BossController : MonoBehaviour
{
    [SerializeField] ZonaCombate zonaBoss;

    private EnemyNavigator enemyNavigator;
    private NavMeshAgent agent;
    private Animator animator;

    private bool combateActivo = false;

    void Awake()
    {
        enemyNavigator = GetComponent<EnemyNavigator>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        enemyNavigator.enabled = false;
    }

    void Update()
    {
        if (zonaBoss == null)
            return;

        if (zonaBoss.jugadorDentro && !combateActivo)
        {
            IniciarCombate();
        }
        else if (!zonaBoss.jugadorDentro && combateActivo)
        {
            DetenerCombate();
        }
    }

    void IniciarCombate()
    {
        combateActivo = true;

        if (agent.isOnNavMesh)
            agent.isStopped = false;

        enemyNavigator.enabled = true;

        Debug.Log("El Rey Esqueleto ha despertado");
    }

    void DetenerCombate()
    {
        combateActivo = false;

        enemyNavigator.enabled = false;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (animator != null)
            animator.SetBool("IsWalking", false);

        Debug.Log("Combate contra el boss detenido");
    }
}
