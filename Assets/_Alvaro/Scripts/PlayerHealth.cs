//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField]
    Image[] liveBar;
    [Range(0, 8)]
    public int lives;

    LevelController levelController;

    [SerializeField]
    GameObject bloodParticles;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();
        updateLiveBar();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void updateLiveBar()
    {

        for (int i = 0; i < liveBar.Length; i++)
        {

            if (i < lives)
            {
                liveBar[i].gameObject.SetActive(true);
            }
            else
            {
                liveBar[i].gameObject.SetActive(false);
            }


        }
    }



    public void TakeDamage()
    {
        if (lives > 0)
        {
            lives--;
            updateLiveBar();
            Instantiate(bloodParticles, transform.position + Vector3.up, Quaternion.identity);

        }

        if (lives <= 0)
        {
            levelController.TriggerReloadLevel();
            //Destroy(this.gameObject);
        }
    }
}
