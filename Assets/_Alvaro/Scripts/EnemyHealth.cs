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

    void Awake()
    {
        maxHealth = health;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        barController = GetComponentInChildren<BarController>();
        //Porque BarController no está en Eneny, si no en su hijo Slider

        barController.UpdateBar(health);
        animator.SetBool("Die", false);
    }

    // Update is called once per frame
    void Update() { }

    public void TakeDamage(float damage)
    {
        // Si ya está muerto, ignorar los disparos
        if (muerto)
        {
            return;
        }

        health = Mathf.Max(0, health - damage);

        barController.UpdateBar(health);

        // Generar partículas de sangre
        GameObject sangre = Instantiate(
            bloodParticles,
            transform.position + Vector3.up,
            Quaternion.identity
        );

        Destroy(sangre, 2f);

        if (health <= 0)
        {
            muerto = true;

            // Generar recompensa una única vez
            Instantiate(doblon, transform.position + Vector3.up, doblon.transform.rotation);

            // Detener movimiento y ataques
            GetComponent<EnemyNavigator>().enabled = false;
            GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;

            // Animación de muerte
            animator.SetBool("IsWalking", false);
            animator.SetBool("Die", true);

            // Destruir enemigo después de la animación
            Destroy(gameObject, 5f);
        }
    }
}
