using UnityEngine;
using UnityEngine.UIElements;

public class FloatingCoinControll : MonoBehaviour
{
    Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, 1f);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time) * 0.1f;
    }
}
