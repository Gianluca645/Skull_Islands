/*using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using System.Collections;
public class EnemySpawn : MonoBehaviour
{

    PlayerImputController player;
    public GameObject Enemy; //Referencia al prefab rocket
    public Transform EnemySpawnPoint;

    [SerializeField]
    float SpawnRate = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<PlayerImputController>();
        StartCoroutine(SpawnRoutine());

    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SpawnRoutine()
    {

        //Mientras que player no sea null, disparará rockets cada cierto tiempo

        while (player)
        {
            yield return new WaitForSeconds(SpawnRate); //Para que lo haga cada cierto tiempo

            GameObject newEnemy = Instantiate(Enemy, EnemySpawnPoint.position, EnemySpawnPoint.rotation);


        }
    }

}

*/


using UnityEngine;
using System.Collections;
using StarterAssets;

public class EnemySpawn : MonoBehaviour
{
    FirstPersonController player;

    public GameObject Enemy;
    public Transform EnemySpawnPoint;
    public ZonaCombate Zona; //(ZonaHorda, ZonaBoss): solo saca enemigos si el jugador está dentro

    [SerializeField]
    float SpawnRate = 10f;

    void Start()
    {
        player = FindAnyObjectByType<FirstPersonController>();
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (player != null)
        {
            yield return new WaitForSeconds(SpawnRate);

            if (player == null)
                yield break;

            if (Zona != null && !Zona.jugadorDentro) // Jugador fuera de la zona: no sale enemigo
                continue;

            if (Enemy == null || EnemySpawnPoint == null)
            {
                Debug.LogError("EnemySpawn: faltan referencias");
                yield break;
            }

            GameObject newEnemy = Instantiate(
                Enemy,
                EnemySpawnPoint.position,
                EnemySpawnPoint.rotation
            );

            Debug.Log("EnemySpawn: enemigo creado en " + newEnemy.transform.position);
        }
    }
}