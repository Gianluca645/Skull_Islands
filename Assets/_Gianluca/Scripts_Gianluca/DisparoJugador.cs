using UnityEngine;
using UnityEngine.InputSystem;

// Diferencia: en primera persona el ratón está bloqueado en el centro,
// por lo tanto el rayo sale del centro de la pantalla.

public class DisparoJugador : MonoBehaviour
{
    [SerializeField]
    GameObject _balaPrefab;

    [SerializeField]
    Transform _puntoDisparo;

    [SerializeField]
    Animator _animatorArma;

    [SerializeField]
    LayerMask _capasApuntables;

    [SerializeField]
    int _balasPorCargador = 20;

    [SerializeField]
    float _tiempoRecarga = 1.5f;

    [SerializeField]
    float _tiempoEntreDisparos = 0.4f;

    private bool _isAttack;
    private int _balas;
    private float _recargando;
    private float _espera;
    private Vector3 _objetivo;
    private CharacterController _controller;

    // MEJORA: referencia a las mejoras del jugador
    private PlayerUpgrades _upgrades;

    // MEJORA: capacidad total del cargador
    public int CapacidadCargador =>
        _balasPorCargador + (_upgrades != null ? _upgrades.ExtraAmmo : 0);

    // MEJORA: tiempo entre disparos según la cadencia
    public float IntervaloDisparo =>
        _tiempoEntreDisparos / (_upgrades != null ? _upgrades.FireRateMultiplier : 1f);

    // MEJORA: consultar las balas actuales desde otros scripts
    public int BalasActuales => _balas;

    // Consultar si el jugador está recargando
    public bool EstaRecargando => _recargando > 0;


    [SerializeField] AudioClip sonidoDisparo;
    AudioSource audioSource;



    void Start()
    {
        _upgrades = GetComponentInParent<PlayerUpgrades>();

        _balas = CapacidadCargador;

        _controller = GetComponent<CharacterController>();

        audioSource = GetComponent<AudioSource>();


    }

    void Update()
    {
        if (_espera > 0)
            _espera -= Time.deltaTime;

        // BALANCEO del arma mientras el jugador anda
        if (_animatorArma && _controller)
        {
            Vector3 v = _controller.velocity;

            _animatorArma.SetBool("Moviendo", new Vector3(v.x, 0f, v.z).magnitude > 0.1f);
        }

        // RECARGANDO, no se puede disparar hasta que acabe
        if (_recargando > 0)
        {
            _recargando -= Time.deltaTime;

            // MEJORA: recargar teniendo en cuenta la capacidad
            if (_recargando <= 0)
                _balas = CapacidadCargador;

            return;
        }

        if (_isAttack)
        {
            _isAttack = false; // Una bala por clic

            if (_balas > 0 && _espera <= 0)
                Fire();
            else if (_balas <= 0)
                Recargar();
        }
    }

    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed;
    }

    public void OnReload(InputValue value)
    {
        if (value.isPressed)
            Recargar();
    }

    private void Fire()
    {
        // Rayo desde el centro de la pantalla
        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f, 0f)
        );

        _objetivo = ray.GetPoint(100f);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000, _capasApuntables))
        {
            _objetivo = hit.point;
        }

        BalaJugador bala = Instantiate(_balaPrefab, _puntoDisparo.position, _puntoDisparo.rotation)
            .GetComponent<BalaJugador>();

        bala.transform.LookAt(_objetivo);

        // MEJORA: aplicar multiplicador de daño
        if (_upgrades != null)
        {
            bala.SetDamageMultiplier(_upgrades.DamageMultiplier);
        }

        _balas--;

        // MEJORA: aplicar cadencia mejorada
        _espera = IntervaloDisparo;

        if (_animatorArma)
        {
            _animatorArma.Play("Disparo", 0, 0f);
            audioSource.PlayOneShot(sonidoDisparo);
        }


    }

    private void Recargar()
    {
        // MEJORA: comprobar la nueva capacidad del cargador
        if (_recargando > 0 || _balas >= CapacidadCargador)
            return;

        _recargando = _tiempoRecarga;

        if (_animatorArma)
            _animatorArma.Play("Recarga", 0, 0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aquamarine;

        if (_puntoDisparo)
            Gizmos.DrawLine(_puntoDisparo.position, _objetivo);

        Gizmos.DrawWireSphere(_objetivo, 0.10f);
    }
}
