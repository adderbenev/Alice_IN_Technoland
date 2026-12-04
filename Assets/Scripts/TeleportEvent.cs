using UnityEngine;
using UnityEngine.UI;

public class TeleportEvent : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator anim;
    [SerializeField] private string arrivalTrigger = "PlayerDetected";

    [Header("Player")]
    [SerializeField] private string playerTag = "Player";

    [Header("Duck Event")]
    [SerializeField] private GameObject duckUFO;
    private SaucerEngine saucerEngine;
    [SerializeField] private GameObject VRCamera;
    [SerializeField] private GameObject OVRRig;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag(playerTag))
        {
            Debug.Log("player detected");
            hasTriggered = true;

            if (anim != null)
            {
                anim.SetTrigger(arrivalTrigger);
            }

            else if (duckUFO != null && VRCamera != null && OVRRig != null) // duck event
            {
                saucerEngine = duckUFO.GetComponent<SaucerEngine>();
                saucerEngine.enabled = true;
                duckUFO.transform.parent = VRCamera.transform;
                OVRRig.SetActive(false);
            }
        }
    }
}
