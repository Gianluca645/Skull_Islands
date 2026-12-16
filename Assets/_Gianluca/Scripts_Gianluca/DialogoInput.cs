using UnityEngine;
using UnityEngine.InputSystem;

public class DialogoInput : MonoBehaviour
{
    NPC_Controller _npc;

    void Start()
    {
        _npc = FindAnyObjectByType<NPC_Controller>();
    }

    public void OnOpcion1(InputValue value) 
    { 
        if (value.isPressed && _npc) _npc.ElegirOpcion(1);
    }
    public void OnOpcion2(InputValue value) 
    { 
        if (value.isPressed && _npc) _npc.ElegirOpcion(2); 
    }
    public void OnOpcion3(InputValue value) 
    { 
        if (value.isPressed && _npc) _npc.ElegirOpcion(3); 
    }
}