using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Aquí lo que se enciende y se apaga es el componente de texto.
public class AvisoPantalla : MonoBehaviour
{
    TMP_Text _texto;

    [SerializeField] Image fondo; // panel oscuro detras del texto

    void Awake()
    {
        _texto = GetComponent<TMP_Text>();
        _texto.enabled = false; // para que este escondido al empezar
        if (fondo)
            fondo.enabled = false;
    }

    // Esto lo enseña el mensaje y lo esconde a los segundos, con el invoke
    public void Mostrar(string mensaje, float segundos)
    {
        _texto.text = mensaje;
        _texto.enabled = true;
        if (fondo)
            fondo.enabled = true;

        CancelInvoke("Ocultar"); // Esto es por si ya había un aviso, empieza a contar de nuevo
        Invoke("Ocultar", segundos);
    }

    void Ocultar()
    {
        _texto.enabled = false;
        if (fondo)
            fondo.enabled = false;
    }
}
