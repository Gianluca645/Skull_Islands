//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements.Experimental;


public class PlayerImputController : MonoBehaviour
{

    Vector2 move = new Vector2(0, 0);  //Vector que guarda la dirección en la que movemos 
    Vector3 direction = new Vector3(0, 0, 0); //Recibe la dirección de move, convierte estos valores en una dirección 3D
    Vector2 mouse = new Vector2(0, 0);


    [SerializeField]
    float speed = 5f; //Velocidad de movimiento

    bool jump;
    bool isGround;
    bool attack;

    Rigidbody rb; //Se añade para que tenga físicas nuestro pesonaje

    [SerializeField]
    float ThrustForce = 500f; //Esto es la fuerza del salto

    private RaycastHit hitmouse; //Información del objeto alcanzado por el raycast
    private Vector3 lookatpos; //Para guardar la posición a la que quereos disparar

    [SerializeField]
    private LayerMask clickableLayers; //Las capas que puede detectar nuestro raycast

    public GameObject rocket; //Referencia al prefab rocket
    public Transform FireStartPos; //Referencia al objeto RocketSpawnPoint



    [SerializeField]
    Animator animator;


    [SerializeField]
    float rotationSpeed = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>(); //Guarda la referencia a rigidbody de unity en rb
        animator = GetComponentInChildren<Animator>();

    }


    // Update is called once per frame
    void Update()
    {

        Move();

        RotateTowardsMouse();


        if (jump)
        {
            Jump();
        }

        if (attack)
        {
            Fire();
            attack = false;
            animator.SetTrigger("Shoot");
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

    /*
        public void Move()
        {

            direction.x = move.x;
            direction.z = move.y;

            transform.Translate(direction.x * Time.deltaTime * speed,
            direction.y * Time.deltaTime * speed,
            direction.z * Time.deltaTime * speed);
        }

    */

    public void Move()
    {
        direction.x = -move.x;
        direction.y = 0;
        direction.z = -move.y;

        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }





    //Creamos dos funciones para mover
    //  OnJump: Detecta cuando se están pulsando las teclas
    //  Jump: Ejecuta el movimiento con los datos que le llegan de OnJump


    public void OnJump(InputValue value)
    {

        if (value.isPressed && isGround)
        {
            jump = true;
            isGround = false;

        }
    }



    private void Jump()
    {
        //Debug.Log("Jumping!"); //Para que se vea en la ventana de comandos 

        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        // Vector3.up = (0,1,0) al multiplicar por la fuerza nos queda el vector de movimiento del salto
        //es decir, por ejemplo, (0,100,0)
        jump = false;
    }




    private void OnAttack(InputValue value)
    {
        //Detecta cuando pulso el botón de atacar

        attack = value.isPressed;
    }

    private void OnMouseMove(InputValue value)
    {
        //Detecta el valor del ratón (vector de 2 valores) y lo guarda en mouse
        Vector2 input = value.Get<Vector2>();

        mouse = input;

        UpdateMousePosInWorld();
    }



    //Necesitamos una función que convierta un vector 2D como es el ratón
    //con una posición en el mundo 3D, para ello la siguiente función 

    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mouse);
        //Creo un rayo que va desde la camara hasta donde apunta el ratón

        if (Physics.Raycast(ray, out hitmouse, 1000, clickableLayers))
        {
            //Guarda la información del rayo en hitmouse con distancia 
            //máxima 1000 y las capas que queremos detectar

            lookatpos = new Vector3(hitmouse.point.x, transform.position.y, hitmouse.point.z);
            //lookatpos = hitmouse.point;

        }
    }




    private void Fire()
    {
        RocketMover newRocket = Instantiate(rocket, FireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();

        newRocket.transform.LookAt(lookatpos);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }




    private void RotateTowardsMouse()
    {
        Vector3 directionToMouse = lookatpos - transform.position;
        directionToMouse.y = 0;

        if (lookatpos != Vector3.zero &&
            directionToMouse.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(directionToMouse);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }


}
