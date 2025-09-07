using Unity.VisualScripting;
using UnityEngine;

public class CoinCollectControl : MonoBehaviour
{
    [SerializeField] GameObject coinCollectEffect;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(coinCollectEffect, transform.position, coinCollectEffect.transform.rotation);
            UIMAnager.Instance.AddScore();
            gameObject.SetActive(false);
        }
    }
}
