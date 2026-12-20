using UnityEngine;
using UnityEngine.AI;
using StarterAssets;

public class Vendedor : MonoBehaviour
{
    [Header("Distancias (en metros)")]
    [SerializeField] float umbralDeteccion = 6f;     // a partir de aquí va hacia el jugador
    [SerializeField] float umbralInteraccion = 2.5f; // a partir de aquí se para y habla

    [Header("Referencias")]
    [SerializeField] Transform puntoVendedor;        // detrás del mostrador
    [SerializeField] GameObject mensaje;             // Mensaje que indica que hacer

    NavMeshAgent _navMeshAgent;
    Animator _animator;
    FirstPersonController _player;

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        _player = FindAnyObjectByType<FirstPersonController>();  
        if (mensaje) mensaje.SetActive(false);
    }

    void Update()
    {
        if (!_player) return;

        float distancia = Vector3.Distance(transform.position, _player.transform.position);

        if (distancia < umbralInteraccion)
        {
            // HABLAR //
            _navMeshAgent.SetDestination(transform.position);
            MirarAlJugador();
            if (mensaje) mensaje.SetActive(true);
            CambiarEstado(false, true);
        }
        else if (distancia < umbralDeteccion)
        {
            // IR HACIA EL JUGADOR // 
            _navMeshAgent.SetDestination(_player.transform.position);
            if (mensaje) mensaje.SetActive(false);
            CambiarEstado(true, false);
        }
        else
        {
            // VUELVE DETRÄS DEL MOSTRADOR //
            _navMeshAgent.SetDestination(puntoVendedor.position);
            if (mensaje) mensaje.SetActive(false);
            bool andando = _navMeshAgent.velocity.magnitude > 0.1f;
            CambiarEstado(andando, false);
        }
    }

    
    void CambiarEstado(bool andar, bool hablar)
    {
        _animator.SetBool("WalkToPlayer", andar);
        _animator.SetBool("Interact", hablar);
        _animator.SetBool("WalkAway", false);
    }


    void MirarAlJugador()
    {
        Vector3 objetivo = _player.transform.position;
        objetivo.y = transform.position.y;
        transform.LookAt(objetivo);
    }
}