//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField]
    Slider slider;

    LevelController levelController;

    [SerializeField] GameObject bloodParticles;

    [SerializeField] float maxHealth = 100f;
    [SerializeField] float damage = 20f;
    private float currentHealth;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();

        currentHealth = maxHealth;
        slider.maxValue = maxHealth;

        updateLiveBar();
    }

    // Update is called once per frame
    void Update()
    {

        updateLiveBar();

    }

    void updateLiveBar()
    {

        slider.value = currentHealth;

    }



    public void TakeDamage()
    {
        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        updateLiveBar();

        if (currentHealth <= 0)
        {
            Debug.Log("Jugador muerto");
            //REINICIO NIVEL
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Rocket"))
        {
            TakeDamage();
            Destroy(other.gameObject);
        }
    }


}
