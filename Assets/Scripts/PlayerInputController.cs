//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements.Experimental;


public class PlayerInputController : MonoBehaviour
{

    Vector2 move = new Vector2(0, 0);  //Vector que guarda la dirección en la que movemos 
    Vector3 direction = new Vector3(0, 0, 0); //Recibe la dirección de move, convierte estos valores en una dirección 3D


    [SerializeField]
    float speed = 5f; //Velocidad de movimiento

    bool jump;
    bool isGround;
    bool attack;    

    Rigidbody rb; //Se añade para que tenga físicas nuestro pesonaje

    [SerializeField]
    float ThrustForce = 500f; //Esto es la fuerza del salto

    [SerializeField]
    Animator animator;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>(); //Guarda la referencia a rigidbody de unity en rb
        animator = GetComponentInChildren<Animator>();
        
        // Inicializamos las variables
        move = Vector2.zero;
        jump = false;
        attack = false;

        // Inicializamos las animaciones
        animator.SetBool("IsWalking", false);
        animator.SetBool("Jump", false);
        animator.ResetTrigger("Hello");

    }


    // Update is called once per frame
    void Update()
    {
        
        Move();

        if (jump)
        {
            Jump();
            jump=false;
        }

        if (attack)
        {
            attack = false;
        }

    }






    //Creamos dos funciones para mover
    //  OnMove: Detecta cuando se están pulsando las teclas y las almacena en move
    //  Move: Ejecuta el movimiento con los datos que le llegan de OnMove

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
        bool walking = move.sqrMagnitude > 0.01f;
        animator.SetBool("IsWalking", walking);

        Debug.Log("IsWalking: " + walking);

    }


    public void Move()
    {
        direction.x = move.x;
        direction.y = 0;
        direction.z = move.y;

        /*transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World);*/

            transform.Translate(direction.x * speed * Time.deltaTime, 0, direction.z *   Time.deltaTime * speed);
        
    }





    //Creamos dos funciones para mover
    //  OnJump: Detecta cuando se están pulsando las teclas
    //  Jump: Ejecuta el movimiento con los datos que le llegan de OnJump


    public void OnJump(InputValue value)
    {

        if (value.isPressed && isGround)
        {
            jump = true;
            animator.SetBool("Jump", true);
            isGround = false;


        }

    }



    private void Jump()
    {
        //Debug.Log("Jumping!"); //Para que se vea en la ventana de comandos 

        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        // Vector3.up = (0,1,0) al multiplicar por la fuerza nos queda el vector de movimiento del salto
        //es decir, por ejemplo, (0,100,0)
        //jump = false;
    }




    private void OnAttack(InputValue value)
    {
        //Detecta cuando pulso el botón de atacar
        if (value.isPressed)
        {
            animator.SetTrigger("Hello");
            Debug.Log("Saludando ");
        }
    }





    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }
    }




}