using UnityEngine;

public class CristalDeAlmasFlotante : MonoBehaviour
{
    [SerializeField] float amplitude = 0.12f;
    [SerializeField] float frequency = 1.8f;
    [SerializeField] float rotationSpeed = 65f;
    private Vector3 origin;

    void Start() { origin = transform.localPosition; }

    void Update()
    {
        transform.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * frequency) * amplitude);
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.Self);
    }
}
