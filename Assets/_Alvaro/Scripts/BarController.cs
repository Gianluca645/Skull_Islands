
using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    public Slider bar;


    [SerializeField]
    public float maxValue = 100f;

    void Awake()
    {
        bar = GetComponent<Slider>();
    }

    public void UpdateBar(float points)
    {
        bar.value = points / maxValue;

        // Porque trabajamos entre 0 y 1, ponemos points=75 y maxvalue=100
        // así que tenemos 0.75
    }
}
