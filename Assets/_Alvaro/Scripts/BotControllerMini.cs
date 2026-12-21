using UnityEngine;
using StarterAssets;

public class BotControllerMini : MonoBehaviour
{
    FirstPersonController player;

    public float SpeakRange = 2f;

    [SerializeField]
    GameObject menuInteraccion;

    void Start()
    {
        player = FindAnyObjectByType<FirstPersonController>();
        menuInteraccion.SetActive(false);
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position, player.transform.position);

        if (distance <= SpeakRange)
        {
            Hablar();
        }
        else
        {
            OcultarMenu();
        }
    }

    void Hablar()
    {
        MirarAlJugador();
        menuInteraccion.SetActive(true);
    }

    void MirarAlJugador()
    {
        Vector3 objetivo = player.transform.position;
        objetivo.y = transform.position.y;

        if (Vector3.Distance(objetivo, transform.position) > 0.01f)
        {
            transform.LookAt(objetivo);
        }
    }

    void OcultarMenu()
    {
        menuInteraccion.SetActive(false);
    }
}