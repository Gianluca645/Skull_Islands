using UnityEngine;

// Regla de las zonas: si la bala da a un enemigo que está dentro de una zona de pelea (horda o boss)
// y el jugador está FUERA de esa zona, la bala se rompe sin hacer daño.
// El prefab de esta bala NO puede tener el tag Rocket porque si no se le quita vida al jugador
public class BalaJugador : MonoBehaviour
{
    private Rigidbody _rigidbody;

    [SerializeField]
    float _speed = 40f;

    [SerializeField]
    float _lifeTime = 3f;

    [SerializeField]
    float _damage = 25f; // 4 disparos mata a un enemigo de 100 de vida

    public bool esDelEnemigo = false; // true = la ha disparado un enemigo

    private float _damageMultiplier = 1f;

    BotController botController;

    public void SetDamageMultiplier(float multiplier)
    {
        _damageMultiplier = multiplier;
    }

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        botController = GetComponent<BotController>();

        Destroy(this.gameObject, _lifeTime); // se rompe sola a los 3 segundos
    }

    void OnTriggerEnter(Collider other)
    {
        // Impacto contra un enemigo
        if (other.CompareTag("Enemy"))
        {
            if (esDelEnemigo)
                return; // así las balas de los enemigos atraviesan a los otros enemigos

            if (JugadorFueraDeLaZonaDe(other.transform.position))
            {
                Destroy(gameObject);
                return;
            }

            EnemyHealth vida = other.GetComponentInParent<EnemyHealth>();

            if (vida != null)
            {
                float finalDamage = _damage * _damageMultiplier;

                vida.TakeDamage(finalDamage);

                Debug.Log("Daño realizado: " + finalDamage);
            }

            Destroy(gameObject);
        }
        // Impacto contra el jugador
        else if (other.CompareTag("Player"))
        {
            PlayerHealth vida = other.GetComponentInParent<PlayerHealth>();

            if (vida != null)
                vida.TakeDamage(_damage);

            Destroy(gameObject);
        }
        // Impacto contra un personaje amistoso
        else if (other.CompareTag("Bot"))
        {
            BotController botController = other.GetComponentInParent<BotController>();

            if (botController != null)
                botController.Huir();

            Destroy(gameObject);
        }
        // Impacto contra paredes, suelo, árboles, etc.
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }

    // true si el enemigo está dentro de alguna zona de pelea y el jugador NO está dentro de esa zona
    private bool JugadorFueraDeLaZonaDe(Vector3 posicionEnemigo)
    {
        string[] nombres = { "ZonaHorda", "ZonaBoss" }; // Tiene que ser estos nombres EXACTOS de los dos triggers en la escena
        for (int i = 0; i < nombres.Length; i++)
        {
            GameObject objeto = GameObject.Find(nombres[i]); // busca el trigger por su nombre
            if (objeto)
            {
                ZonaCombate zona = objeto.GetComponent<ZonaCombate>();
                // jugadorDentro cambia ZonaCombate: true cuando el jugador entra, false cuando sale
                if (zona && zona.Contiene(posicionEnemigo) && !zona.jugadorDentro)
                    return true;
            }
        }
        return false;
    }

    // BALANCEO: establecer el daño individual de cada enemigo
    public void SetEnemyDamage(int damage)
    {
        _damage = damage;
    }
}
