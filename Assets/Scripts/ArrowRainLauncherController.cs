using UnityEngine;

public class ArrowRainLauncherController : MonoBehaviour
{
    [SerializeField] GameObject arrowRainPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SpawnArrowRain", 2.0f);
    }

    void SpawnArrowRain()
    {
        Instantiate(arrowRainPrefab, transform.position, arrowRainPrefab.transform.rotation);
        Destroy(gameObject);
    }
}
