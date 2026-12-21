using UnityEngine;
using UnityEngine.InputSystem;

public class MenuInicio : MonoBehaviour
{
    LevelController levelController;

    void Start()
    {
        levelController = FindAnyObjectByType<LevelController>();
    }

    public void OnEmpezarPartida(InputValue value)
    {
        if (value.isPressed)
        {
            levelController.LoadNextLevel();
        }
    }
}