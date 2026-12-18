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
    void Update()
    {

    }

    public void TakeDamage(float damage)
    {
        health = health - damage;

        barController.UpdateBar(health);

        Instantiate(bloodParticles, transform.position + Vector3.up, Quaternion.identity);
        Destroy(bloodParticles, 2f);

        if (health <= 0)
        {

            Instantiate(doblon, transform.position + Vector3.up, doblon.transform.rotation);


            // Detener el movimiento y los ataques
            GetComponent<EnemyNavigator>().enabled = false;
            GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;



            animator.SetBool("IsWalking", false);
            animator.SetBool("Die", true);

            //Porque doblon es hijo de enemy, si destruyo enemy destruyo doblon
            Destroy(this.gameObject, 5f);



        }
    }


}
