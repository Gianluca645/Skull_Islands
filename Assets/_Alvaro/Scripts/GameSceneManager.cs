using UnityEngine;

public class GameSceneManager : MonoBehaviour
{

    public static GameSceneManager instance; //Singleton, solo hay una instancia en esta clase
    public int point;
    public int point_at_level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            point = 0;
            point_at_level = 0;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LevelPoint()
    {
        point_at_level = point;
    }

    public void ResetScore()
    {
        point = point_at_level;

    }
}
