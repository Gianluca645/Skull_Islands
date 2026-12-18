using UnityEngine;

public class RocketMover : MonoBehaviour
{

    private Rigidbody rigidbody;
    [SerializeField]
    public float speed;
    PlayerHealth playerHealth;
    EnemyHealth enemyHealth;


    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody.linearVelocity = transform.forward * speed;
        //Realmente en los apuntes pone transform.forward, pero como mi cápsula está rotada
        //90 grados he puesto transform.up

        playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("¡Jugador alcanzado!");

        /*if (other.gameObject.CompareTag("Player"))
        {
            //Debug.Log("¡Jugador muerto!");
            playerHealth.TakeDamage();
            Destroy(this.gameObject);
        }*/

        if (other.gameObject.CompareTag("Enemy"))
        {
            enemyHealth = other.GetComponent<EnemyHealth>();

            enemyHealth.TakeDamage(25f);
            Destroy(this.gameObject);
        }
    }


}

