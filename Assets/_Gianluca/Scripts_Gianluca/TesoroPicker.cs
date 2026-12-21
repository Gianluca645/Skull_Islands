using UnityEngine;

public class TesoroPicker : MonoBehaviour
{
    [SerializeField] string textoTesoro = "¡YA TIENES EL TESORO, HUYE AL BARCO!";
    [SerializeField] float duracionAviso = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BarcoSalida barco = FindAnyObjectByType<BarcoSalida>();
            if (barco) barco.tieneTesoro = true;

            AvisoPantalla aviso = FindAnyObjectByType<AvisoPantalla>();
            if (aviso) aviso.Mostrar(textoTesoro, duracionAviso);

            Debug.Log("¡Tesoro conseguido! Ve al barco");
            Destroy(this.gameObject);
        }
    }
}
