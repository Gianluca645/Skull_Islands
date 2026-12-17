using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{


    [SerializeField]
    float health = 100f;
    BarController barController;

    [SerializeField]
    GameObject bloodParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barController = GetComponentInChildren<BarController>();
        //Porque BarController no está en Eneny, si no en su hijo Slider

        barController.UpdateBar(health);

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

        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
    }


}
