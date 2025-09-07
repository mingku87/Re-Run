using UnityEngine;

public class GhostFloatingEffect : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.localPosition = new Vector3(0, Mathf.Sin(Time.time * 2) * 0.1f, 0);
    }

}
