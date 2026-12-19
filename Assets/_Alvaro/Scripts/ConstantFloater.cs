/*using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ConstantFloater : MonoBehaviour
{

    [SerializeField]
    float amplitude = 2f;

    [SerializeField]
    float frecuency = 2f;

    [SerializeField]
    float speed = 2f;

    Vector3 startPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {

        float newY = startPos.y + Mathf.Sin(Time.time * frecuency) * amplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
        transform.Rotate(0, 0, speed * Time.deltaTime);

    }



}

*/

using UnityEngine;

public class ConstantFloater : MonoBehaviour
{
    [SerializeField] float amplitude = 0.15f;
    [SerializeField] float frecuency = 2f;
    [SerializeField] float speed = 60f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Movimiento vertical
        float newY = startPos.y +
            Mathf.Sin(Time.time * frecuency) * amplitude;

        transform.localPosition =
            new Vector3(startPos.x, newY, startPos.z);

        // Rotación sobre el eje vertical del mundo
        transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.World);
    }
}