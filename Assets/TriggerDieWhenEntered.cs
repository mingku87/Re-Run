using UnityEngine;

public class TriggerDieWhenEntered : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other != null)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                PlayerController.Instance.Die();
                Debug.Log("test");
            }
        }
    }
}