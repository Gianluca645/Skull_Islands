using UnityEngine;
using UnityEngine.InputSystem;

// Diferencia: en primera persona el ratón está bloqueado en el centro, por lo tanto el rayo sale del centro de la pantalla.
public class DisparoJugador : MonoBehaviour
{
    [SerializeField] GameObject _balaPrefab;        // prefab BalaJugador
    [SerializeField] Transform _puntoDisparo;       // objeto vacío en la punta del cañón de la pistola
    [SerializeField] Animator _animatorArma;        // Animator del objeto "Arma" (Disparo, Recarga y Caminar)
    [SerializeField] LayerMask _capasApuntables;    // todo menos Player, Weapon e Ignore Raycast

    [SerializeField] int _balasPorCargador = 20;
    [SerializeField] float _tiempoRecarga = 1.5f;        // igual que lo que dura la animación Recarga
    [SerializeField] float _tiempoEntreDisparos = 0.4f;

    private bool _isAttack;
    private int _balas;
    private float _recargando;      // tiempo de recarga que queda
    private float _espera;          // tiempo que queda hasta poder volver a disparar
    private Vector3 _objetivo;
    private CharacterController _controller;    // el que mueve al jugador en Starter Assets

    void Start()
    {
        _balas = _balasPorCargador;
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (_espera > 0) _espera -= Time.deltaTime;

        // BALANCEO, para que el arma sube y baja mientras el jugador anda, es el parámetro Moviendo del Animator
        if (_animatorArma && _controller)
        {
            Vector3 v = _controller.velocity;
            _animatorArma.SetBool("Moviendo", new Vector3(v.x, 0f, v.z).magnitude > 0.1f);
        }

        // RECARGANDO, no se puede disparar hasta que acabe
        if (_recargando > 0)
        {
            _recargando -= Time.deltaTime;
            if (_recargando <= 0) _balas = _balasPorCargador;
            return;
        }

        if (_isAttack)
        {
            _isAttack = false;                            // una bala por clic como hicimos en tinyshooter
            if (_balas > 0 && _espera <= 0) Fire();
            else if (_balas <= 0) Recargar();             // para que sin balas ya recarga sola
        }
    }

    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed;
    }

    public void OnReload(InputValue value)
    {
        if (value.isPressed) Recargar();
    }

    private void Fire()
    {
        // Rayo desde la cámara por el centro de la pantalla (donde apunta el jugador)
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        _objetivo = ray.GetPoint(100f);                                   // para que si no da a nada, apunta lejos
        if (Physics.Raycast(ray, out RaycastHit hit, 1000, _capasApuntables)) _objetivo = hit.point; // raycast checkea hasta 1000m

        BalaJugador bala = Instantiate(_balaPrefab, _puntoDisparo.position, _puntoDisparo.rotation).GetComponent<BalaJugador>();
        bala.transform.LookAt(_objetivo);

        _balas--;
        _espera = _tiempoEntreDisparos;
        if (_animatorArma) _animatorArma.Play("Disparo", 0, 0f);       // así lanzo una animación desde codigo
    }

    private void Recargar()
    {
        if (_recargando > 0 || _balas == _balasPorCargador) return;   // ya estará recargando o el cargador estará lleno
        _recargando = _tiempoRecarga;
        if (_animatorArma) _animatorArma.Play("Recarga", 0, 0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aquamarine;
        if (_puntoDisparo) Gizmos.DrawLine(_puntoDisparo.position, _objetivo);
        Gizmos.DrawWireSphere(_objetivo, 0.10f);
    }
}