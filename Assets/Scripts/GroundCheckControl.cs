using UnityEngine;

public class GroundCheckControl : MonoBehaviour
{
    public bool isGrounded = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.groundTag))
        {
            isGrounded = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConstant.groundTag))
        {
            isGrounded = false;
        }
    }
}
