using UnityEngine;

public class HiddenSpikeController : MonoBehaviour
{
    // TODO this is exactly same as activate object at stage script.

    [SerializeField] private GameObject spikes;
    void Awake()
    {
        GameManager.Instance.OnStageStart += Initialize;
        spikes.SetActive(false);
    }

    public void Initialize()
    {
        if (GameManager.stage < GameConstant.hiddenSpikeStage) return;
        spikes.SetActive(true);
    }
}
