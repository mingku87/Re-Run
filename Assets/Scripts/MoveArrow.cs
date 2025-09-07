using Unity.VisualScripting;
using UnityEngine;

public class MoveArrow : MonoBehaviour
{
    [SerializeField] float arrowSpeed = 15f;
    bool stopped;
    BoxCollider triggerBox;
    [SerializeField] GameObject arrowDestroyEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5f);
        triggerBox = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!stopped)
        {
            transform.Translate(Vector3.up * arrowSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!stopped)
        {
            if (!other.CompareTag("ArrowTrap"))
            {
                stopped = true;
                triggerBox.enabled = false;
                arrowSpeed = 0;
                Instantiate(arrowDestroyEffect, transform.position, arrowDestroyEffect.transform.rotation);
                Destroy(gameObject);
            }
        }
    }
}
