using UnityEngine;

public class DuckLanding : MonoBehaviour
{
    [SerializeField] private GameObject landingSpotUI;
    [SerializeField] private GameObject duckUFO;
    [SerializeField] private GameObject duckUFOCollider;
    [SerializeField] private GameObject OVRRig;
    private bool hasLanded = false;
    private SaucerEngine saucerEngine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasLanded) return;

        if (other.gameObject == duckUFOCollider)
        {
            hasLanded = true;
            landingSpotUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!hasLanded) return;

        if (other.gameObject == duckUFOCollider)
        {
            hasLanded = false;
            landingSpotUI.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasLanded) return;

        // if button B on right VR controller is pressed
        if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.RTouch))
            ExitSaucer();
    }

    private void ExitSaucer()
    {
        saucerEngine = duckUFO.GetComponent<SaucerEngine>();
        saucerEngine.enabled = false;
        duckUFO.transform.parent = null;
        OVRRig.SetActive(true);
        landingSpotUI.SetActive(false);
        hasLanded = false;
    }
}
