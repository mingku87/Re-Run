using Unity.VisualScripting;
using UnityEngine;

public class SetActiveOnStage : MonoBehaviour
{
    [SerializeField] int StageToActivate;
    [SerializeField] GameObject ObjectToActivate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        GameManager.Instance.OnStageStart += SetActive;
        ObjectToActivate.SetActive(false);
    }

    void SetActive()
    {
        if (GameManager.stage >= StageToActivate)
        {
            ObjectToActivate.SetActive(true);
        }
    }
}
