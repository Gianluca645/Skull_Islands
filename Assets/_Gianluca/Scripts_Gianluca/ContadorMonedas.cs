using UnityEngine;

public class ContadorMonedas : MonoBehaviour
{
    [SerializeField] int valor = 50;     // Cada moneda vale 50

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerWallet wallet = other.GetComponentInParent<PlayerWallet>();
            if (wallet)
            {
                wallet.AddCoins(valor);
                Debug.Log("Moneda obtenida: +" + valor);
            }
            Destroy(this.gameObject);
        }
    }
}