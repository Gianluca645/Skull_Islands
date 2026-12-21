using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{

    bool isreload;
    [SerializeField]
    float ReloadLapseTime = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (isreload)
        {
            isreload = false;
            Invoke("ReloadLevel", ReloadLapseTime);
        }

    }

    public void TriggerReloadLevel()
    {
        isreload = true;
    }

    public void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
        GameSceneManager.instance.ResetScore(); // Si decidimos usar mi codigo de ContadorMoneda, eliminamos estas lineas de GameSceneManager

        //Guarda en currentScene la escena actual en la que estamos
        //Luego la carga

    }


    public void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        GameSceneManager.instance.LevelPoint(); // y eliminamos esta
        SceneManager.LoadScene((currentScene + 1) % SceneManager.sceneCountInBuildSettings);

    }
}
