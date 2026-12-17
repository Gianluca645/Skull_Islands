using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreBoardManager : MonoBehaviour
{

    [SerializeField] TMP_Text scoreboard;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreboard.text = GameSceneManager.instance.point.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void IncreaseEscore(int amount)
    {
        GameSceneManager.instance.point += amount;
        scoreboard.text = GameSceneManager.instance.point.ToString();
        //Debug.Log(GameSceneManager.instance.point + " " + scoreboard.text);
    }

    //Añado esta función que devuelve la puntuación para el final

    public int GetScore()
    {
        return GameSceneManager.instance.point;
    }

}
