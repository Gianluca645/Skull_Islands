using UnityEngine;

// Se comprueba en cada frame, así ningún otro script puede volver a mostrarlo.
// Tuve que hacer este codigo porque en la build no se bloqueaba solo ya que el Starter Assets solo lo hace al cambiar el foco de la ventana.
public class BloquearCursor : MonoBehaviour
{
    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
