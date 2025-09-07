using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using NUnit.Framework.Constraints;

public class BlockController : MonoBehaviour
{
    [SerializeField] private GameObject disappearTrigger;
    private bool fliped;
    private Vector3 startPos;
    private float moveDistance = 3.0f;
    private bool hasTriggerWork;

    [SerializeField] ParticleSystem brakeParticle;
    [SerializeField] private bool broken;

    void Awake()
    {
        GameManager.Instance.OnStageStart += Initialize;
        //GameManager.Instance.OnStageRestart += Initialize;
        startPos = transform.position;
    }

    public void Initialize()
    {
        transform.position = startPos;
        disappearTrigger.SetActive(true);
        gameObject.SetActive(true);
        hasTriggerWork = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;
        if (hasTriggerWork == true) return;
        bool breakCheck = GameManager.stage < GameConstant.flipBoardStage;
        if (broken) breakCheck = !breakCheck;
        if (breakCheck) return;
        Disappear();
    }

    public void Disappear()
    {
        hasTriggerWork = true;
        Instantiate(brakeParticle, transform.position, Quaternion.identity);
        gameObject.SetActive(false);
    }
}