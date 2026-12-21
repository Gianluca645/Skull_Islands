using UnityEngine;

public class TesoroPicker : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BarcoSalida barco = FindAnyObjectByType<BarcoSalida>();
            if (barco) barco.tieneTesoro = true;

            Debug.Log("¡Tesoro conseguido! Ve al barco");
            Destroy(this.gameObject);
        }
    }
}
