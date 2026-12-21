using UnityEngine;

public class FireDeath : MonoBehaviour
{

    LevelController levelController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            levelController.ReloadLevel();

        }
    }
}
