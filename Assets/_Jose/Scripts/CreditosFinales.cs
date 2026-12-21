using UnityEngine;
using TMPro;

public class CreditosFinales : MonoBehaviour
{
    [SerializeField] TMP_Text creditos;          // este es el texto que dice Creador por...
    [SerializeField] float distancia = 300f;     // esto es cuánto más abajo empieza 
    [SerializeField] float velocidad = 60f;      // esto son los píxeles por segundo que sube

    RectTransform _rect;
    Vector2 _destino;                            // esta es la posición donde lo hemos dejado en el editor

    void Start()
    {
        if (creditos)
        {
            _rect = creditos.rectTransform;
            _destino = _rect.anchoredPosition;
            _rect.anchoredPosition = _destino - new Vector2(0f, distancia);   // para que empieza más abajo. Vector2 es (x,y), // donde distancia es 300. Lo pone en esa posicion 
        }
    }

    void Update()
    {
        if (_rect)
        {
            // Esto es para que sube hacia su sitio y se para al llegar
            _rect.anchoredPosition = Vector2.MoveTowards(_rect.anchoredPosition, _destino, velocidad * Time.deltaTime);
        }
    }
}

