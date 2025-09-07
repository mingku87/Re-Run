using UnityEngine;

public class ArrowRainSpawnerController : MonoBehaviour
{
    [SerializeField] float arrowSpawnTimerSetInSeconds = 7f;
    [SerializeField] GameObject ArrowLauncherPrefab;
    BoxCollider spawnRange;
    float arrowSpawnTImer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        arrowSpawnTImer = arrowSpawnTimerSetInSeconds;
        spawnRange = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        arrowSpawnTImer -= Time.deltaTime; 
        if (arrowSpawnTImer < 0)
        {
            arrowSpawnTImer += arrowSpawnTimerSetInSeconds;
            CreateArrowLauncher();
        }
    }
    void CreateArrowLauncher()
    {
        for (var i = 0; i < 5; i++)
        {
            Vector3 randomSpawnPoint = GetRandomPointInRange();
            Instantiate(ArrowLauncherPrefab, randomSpawnPoint, ArrowLauncherPrefab.transform.rotation);
        }
    }

    Vector3 GetRandomPointInRange()
    {
        Bounds bounds = spawnRange.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);
        
        return new Vector3 (randomX, transform.position.y, randomZ);
    }

}
