using UnityEngine;

public class CoinActivator : MonoBehaviour
{
    [SerializeField] GameObject coin;

    void Awake()
    {
        GameManager.Instance.OnStageStart += Initialize;
        //GameManager.Instance.OnStageRestart += Initialize;
    }

    public void Initialize()
    {
        coin.SetActive(true);
    }
}
