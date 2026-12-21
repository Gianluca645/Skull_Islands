using UnityEngine;
using UnityEngine.InputSystem;

public class MenuInicio : MonoBehaviour
{
    LevelController levelController;

    void Start()
    {
        levelController = GetComponent<LevelController>();
    }

    void Update()
    {
        // Botón START del mando
        if (Gamepad.current != null &&
            Gamepad.current.startButton.wasPressedThisFrame)
        {
            EmpezarPartida();
        }

        // Tecla ENTER del teclado
        else if (Keyboard.current != null &&
                 Keyboard.current.enterKey.wasPressedThisFrame)
        {
            EmpezarPartida();
        }
    }

    public void EmpezarPartida()
    {
        levelController.LoadNextLevel();
    }
}