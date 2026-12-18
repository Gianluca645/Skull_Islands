//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements.Experimental;


public class Rocketshoot : MonoBehaviour
{

    Rigidbody rb;
    bool attack;

    public GameObject rocket; //Referencia al prefab rocket
    [SerializeField]
    public Transform FireStartPos; //Referencia al objeto RocketSpawnPoint
    private Vector3 lookatpos;

    [SerializeField]
    Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>(); //Guarda la referencia a rigidbody de unity en rb
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (attack)
        {
            Fire();
            attack = false;

        }

    }






    private void OnAttack(InputValue value)
    {
        //Detecta cuando pulso el botón de atacar

        attack = value.isPressed;
    }




    private void Fire()
    {
        RocketMover newRocket = Instantiate(rocket, FireStartPos.position, FireStartPos.rotation).GetComponent<RocketMover>();

        //newRocket.firedByPlayer = true;
    }





}
