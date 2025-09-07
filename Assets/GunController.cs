using UnityEngine;

public class GunController : MonoBehaviour
{
    [SerializeField] float bulletSpawnTimerSetInSeconds = 4f;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject bulletEffectPrefab;
    [SerializeField] GameObject barrel;

    BoxCollider spawnRange;
    float bulletSpawnTImer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletSpawnTImer = bulletSpawnTimerSetInSeconds;
        spawnRange = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        bulletSpawnTImer -= Time.deltaTime;
        if (bulletSpawnTImer < 0)
        {
            bulletSpawnTImer += bulletSpawnTimerSetInSeconds;
            CreateBullet();
        }
    }
    void CreateBullet()
    {
        Instantiate(bulletPrefab, barrel.transform.position, barrel.transform.rotation);
        Instantiate(bulletEffectPrefab, barrel.transform.position, barrel.transform.rotation);
    }
}
