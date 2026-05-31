using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public int cantidadZombies = 10;
    public float radioSpawn = 50f;
    public float tiempoEntreActivaciones = 60f;

    private bool puedeActivarse = true;
    private Collider zonaTrigger;
    private GameManager gameManager;

    public static int zombiesActivos = 0;
    public static int maxZombiesActivos = 100;

    void Start()
    {
        zonaTrigger = GetComponent<Collider>();
        InvokeRepeating(nameof(ReactivarSpawner), tiempoEntreActivaciones, tiempoEntreActivaciones);
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (puedeActivarse && other.CompareTag("Player"))
        {
            puedeActivarse = false;
            int zombiesExtra = gameManager.zombiesMuertos / 5;
            int totalZombiesDeseados = cantidadZombies + zombiesExtra;
            int zombiesQueSePuedenCrear = ZombieSpawner.maxZombiesActivos - ZombieSpawner.zombiesActivos;

            int zombiesACrear = Mathf.Min(totalZombiesDeseados, zombiesQueSePuedenCrear);

            for (int i = 0; i < zombiesACrear; i++)
            {
                SpawnZombie();
            }

            zonaTrigger.enabled = false;
        }
    }

    void ReactivarSpawner()
    {
        puedeActivarse = true;
        zonaTrigger.enabled = true;
    }

    void SpawnZombie()
    {
        if (zombiesActivos >= maxZombiesActivos)
            return;

        for (int i = 0; i < 10; i++)
        {
            Vector3 posicionAleatoria = transform.position + Random.insideUnitSphere * radioSpawn;
            posicionAleatoria.y += 10f;

            if (NavMesh.SamplePosition(posicionAleatoria, out NavMeshHit hit, 20f, NavMesh.AllAreas))
            {
                Instantiate(zombiePrefab, hit.position, Quaternion.identity);
                zombiesActivos++;
                return;
            }
        }
    }
}
