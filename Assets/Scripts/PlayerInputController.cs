/*
La razon por usar el "if (animator)" antes de cada animator.SetBool:
- La cápsula que usamos como jugador NO tiene componente Animator, así que GetComponentInChildren<Animator>() devuelve null.
- Si llamamos a animator.SetBool(...) sobre algo null, Unity lanza un error
- Con "if (animator)" solo tocamos las animaciones si el Animator existe.
- Así el MISMO script sirve para la cápsula (sin animaciones) y para un
personaje animado (con Animator), sin errores en ninguno de los dos casos.
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    Vector2 move = new Vector2(0, 0);       // Dirección en la que movemos (teclado/mando)
    Vector3 direction = new Vector3(0, 0, 0); // Esa dirección convertida a 3D

    [SerializeField]
    float speed = 5f;                       // Velocidad de movimiento

    [SerializeField]
    float ThrustForce = 15000f;             // Fuerza del salto (ajústala en el Inspector)

    bool jump;
    bool isGround;

    Rigidbody rb;                           // Para que el jugador tenga físicas
    Animator animator;                      // Puede no existir (la cápsula no tiene)

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        move = Vector2.zero;
        jump = false;

        if (animator)
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("Jump", false);
        }
    }

    void Update()
    {
        Move();

        if (jump)
        {
            Jump();
            jump = false;
        }
    }

    // ---------- MOVIMIENTO ----------
    // OnMove: recibe las teclas pulsadas y las guarda en move
    // Move: ejecuta el movimiento con esos datos

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();

        if (animator)
            animator.SetBool("IsWalking", move.sqrMagnitude > 0.01f);
    }

    void Move()
    {
        direction.x = move.x;
        direction.y = 0;
        direction.z = move.y;

        transform.Translate(direction.x * speed * Time.deltaTime, 0, direction.z * speed * Time.deltaTime);
    }

    // ---------- SALTO ----------
    // OnJump: detecta cuándo se pulsa SPACE (solo si estamos en el suelo)
    // Jump: da un "empujón" hacia arriba al Rigidbody

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGround)
        {
            jump = true;
            isGround = false;

            if (animator)
                animator.SetBool("Jump", true);
        }
    }

    void Jump()
    {
        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
    }

    // ---------- SUELO ----------
    // Al tocar algo con el tag "Ground" volvemos a poder saltar

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;

            if (animator)
                animator.SetBool("Jump", false);
        }
    }
}
