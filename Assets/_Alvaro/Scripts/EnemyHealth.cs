using StarterAssets;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    float health = 100f;
    BarController barController;

    [SerializeField]
    GameObject bloodParticles;

    [SerializeField]
    GameObject doblon;

    [SerializeField]
    Slider slider;
    Animator animator;

    private bool muerto = false;

    // Información para la interfaz de los bosses
    private float maxHealth;

    public float CurrentHealth => health;
    public float MaxHealth => maxHealth;
    public bool IsDead => muerto;


    [SerializeField] AudioClip grito;
    AudioSource audioSource;






    void Awake()
    {
        maxHealth = health;
    }

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        barController = GetComponentInChildren<BarController>();
        audioSource = GetComponent<AudioSource>();

        // Permitir enemigos sin barra de vida flotante
        if (barController != null)
            barController.UpdateBar(health);

        if (animator != null)
            animator.SetBool("Die", false);
    }

    // Restaurar la vida al abandonar un combate contra un boss
    public void ResetHealth()
    {
        if (muerto)
            return;

        health = maxHealth;

        if (barController != null)
            barController.UpdateBar(health);
    }

    public void TakeDamage(float damage)
    {
        // Si ya está muerto, ignorar los disparos
        if (muerto)
            return;

        health = Mathf.Max(0, health - damage);

        if (barController != null)
            barController.UpdateBar(health);

        // Generar partículas de sangre
        if (bloodParticles != null)
        {
            GameObject sangre = Instantiate(
                bloodParticles,
                transform.position + Vector3.up,
                Quaternion.identity
            );

            Destroy(sangre, 2f);
        }

        if (health <= 0)
        {
            muerto = true;

            // Generar recompensa una única vez
            if (doblon != null)
            {
                Instantiate(
                    doblon,
                    transform.position + Vector3.up,
                    doblon.transform.rotation
                );
            }

            // Detener movimiento y ataques
            EnemyNavigator navigator = GetComponent<EnemyNavigator>();

            if (navigator != null)
                navigator.enabled = false;

            UnityEngine.AI.NavMeshAgent agent =
                GetComponent<UnityEngine.AI.NavMeshAgent>();

            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
                agent.isStopped = true;

            // Animación de muerte
            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("Die", true);

                audioSource.PlayOneShot(grito);
            }

            // Destruir enemigo después de la animación
            Destroy(gameObject, 5f);
        }
    }
}