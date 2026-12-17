using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GoldPicker : MonoBehaviour
{


    ScoreBoardManager scoreBoardManager; //Referencia al otro código



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();

    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Moneda obtenida!!");
            scoreBoardManager.IncreaseEscore(1);
            Destroy(this.gameObject);
        }
    }
}
