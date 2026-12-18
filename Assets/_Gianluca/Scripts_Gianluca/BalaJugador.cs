using UnityEngine;


// Regla de las zonas: si la bala da a un enemigo que está dentro de una zona de pelea (horda o boss)
// y el jugador está FUERA de esa zona, la bala se rompe sin hacer daño.
// El prefab de esta bala NO puede tener el tag Rocket porque si no se le quita vida al jugador
public class BalaJugador : MonoBehaviour
{
    private Rigidbody _rigidbody;
    [SerializeField] float _speed = 40f;
    [SerializeField] float _lifeTime = 3f;
    [SerializeField] float _damage = 25f;       // 4 disparos mata a un enemigo de 100 de vida

    BotController botController;


    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        botController = GetComponent<BotController>();
        Destroy(this.gameObject, _lifeTime);       // se rompe sola a los 3 segundos
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (JugadorFueraDeLaZonaDe(other.transform.position))
            {
                Destroy(this.gameObject);          // la bala se rompe y no hace daño
                return;
            }

            EnemyHealth vida = other.GetComponentInParent<EnemyHealth>();   // esto es por si el collider está en un hijo
            if (vida) vida.TakeDamage(_damage);
            Destroy(this.gameObject);
        }
        else if (!other.CompareTag("Player") && !other.isTrigger)
        {
            Destroy(this.gameObject);              // choca con cualquier otra cosa y se rompe
        }


        if (other.CompareTag("Bot"))
        {
            BotController botController = other.GetComponentInParent<BotController>();
            botController.Huir();
        }

    }

    // true si el enemigo está dentro de alguna zona de pelea y el jugador NO está dentro de esa zona
    private bool JugadorFueraDeLaZonaDe(Vector3 posicionEnemigo)
    {
        string[] nombres = { "ZonaHorda", "ZonaBoss" };      // Tiene que ser estos nombres EXACTOS de los dos triggers en la escena
        for (int i = 0; i < nombres.Length; i++)
        {
            GameObject objeto = GameObject.Find(nombres[i]);    // busca el trigger por su nombre
            if (objeto)
            {
                ZonaCombate zona = objeto.GetComponent<ZonaCombate>();
                // jugadorDentro cambia ZonaCombate: true cuando el jugador entra, false cuando sale
                if (zona && zona.Contiene(posicionEnemigo) && !zona.jugadorDentro) return true;
            }
        }
        return false;
    }
}
