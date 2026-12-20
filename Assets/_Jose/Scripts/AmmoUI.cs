using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] DisparoJugador disparoJugador;
    [SerializeField] TMP_Text ammoText;

    [Header("Colores")]
    [SerializeField] Color colorNormal = new Color32(255, 210, 122, 255);
    [SerializeField] Color colorPocaMunicion = Color.red;
    [SerializeField] Color colorRecarga = Color.white;

    [Header("Configuración")]
    [SerializeField] int avisoMunicion = 5;

    private int ultimaMunicion = -1;
    private int ultimaCapacidad = -1;
    private bool ultimaRecarga = false;

    void Start()
    {
        if (disparoJugador == null || ammoText == null)
        {
            Debug.LogError("AmmoUI: Faltan referencias");
            enabled = false;
        }
    }

    void LateUpdate()
    {
        int actuales = disparoJugador.BalasActuales;
        int capacidad = disparoJugador.CapacidadCargador;
        bool recargando = disparoJugador.EstaRecargando;

        // Actualizar únicamente cuando cambia algún valor
        if (actuales == ultimaMunicion &&
            capacidad == ultimaCapacidad &&
            recargando == ultimaRecarga)
        {
            return;
        }

        ultimaMunicion = actuales;
        ultimaCapacidad = capacidad;
        ultimaRecarga = recargando;

        if (recargando)
        {
            ammoText.text = "Recargando...";
            ammoText.color = colorRecarga;
            return;
        }

        ammoText.text = actuales + " / " + capacidad;

        if (actuales <= avisoMunicion)
            ammoText.color = colorPocaMunicion;
        else
            ammoText.color = colorNormal;
    }
}
