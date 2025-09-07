using UnityEngine;

public class GhostControl : MonoBehaviour
{
    [SerializeField] GameObject target;
    float speed = 1f;

    Vector3 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.OnStageRestart += Initialize;
        GameManager.Instance.OnStageStart += Initialize;
        startPosition = gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target.transform.position);
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }

    public void Initialize()
    {
        transform.position = startPosition;
    }
}
