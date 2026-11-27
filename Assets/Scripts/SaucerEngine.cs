using UnityEngine;
using UnityEngine.InputSystem;

public class SaucerEngine : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The root object that will actually move. This can be the saucer root or a parent.")]
    public GameObject moving_object;

    [Tooltip("The visual saucer model that is shown/hidden by board_saucer and leave_saucer.")]
    public GameObject saucer_model;

    [Header("Movement Speeds")]
    public float forwardSpeed = 5f;
    public float rotationSpeed = 30f;
    public float verticalSpeed = 3f;

    [Header("Input Settings")]
    public float thumbstickDeadzone = 0.1f;
    public bool useKeyboard = true;
    public bool useControllers = true;

    [Header("Debug")]
    [Tooltip("Toggle at runtime in the Inspector to test controls without boarding.")]
    public bool isSaucerActive = false;

    void Update()
    {
        if (!isSaucerActive)
            return;

        OVRInput.Update();

        float forwardInput = 0f;
        float rotationInput = 0f;
        float verticalInput = 0f;

        // ------------------------------------------------------------
        // 1. KEYBOARD INPUT (New Input System)
        // ------------------------------------------------------------
        if (useKeyboard && Keyboard.current != null)
        {
            var kb = Keyboard.current;

            // W / S : forward / backward
            if (kb.wKey.isPressed) forwardInput += 1f;
            if (kb.sKey.isPressed) forwardInput -= 1f;

            // D / A : rotate right / left around Y
            if (kb.dKey.isPressed) rotationInput += 1f;
            if (kb.aKey.isPressed) rotationInput -= 1f;

            // Q / E : up / down
            if (kb.qKey.isPressed) verticalInput += 1f;
            if (kb.eKey.isPressed) verticalInput -= 1f;
        }

        // ------------------------------------------------------------
        // 2. OCULUS CONTROLLER INPUT (OVRInput — unchanged)
        // ------------------------------------------------------------
        if (useControllers)
        {
            // Right thumbstick: Y = forward/back, X = rotate around Y
            Vector2 rightStick = ApplyDeadzone(OVRInput.Get(
                OVRInput.Axis2D.SecondaryThumbstick));
            forwardInput += rightStick.y;
            rotationInput += rightStick.x;

            // Left thumbstick: Y = up/down
            Vector2 leftStick = ApplyDeadzone(OVRInput.Get(
                OVRInput.Axis2D.PrimaryThumbstick));
            verticalInput += leftStick.y;
        }

        forwardInput = Mathf.Clamp(forwardInput, -1f, 1f);
        rotationInput = Mathf.Clamp(rotationInput, -1f, 1f);
        verticalInput = Mathf.Clamp(verticalInput, -1f, 1f);

        // ------------------------------------------------------------
        // 3. APPLY MOVEMENT TO moving_object
        // ------------------------------------------------------------
        if (moving_object == null)
            return;

        Transform t = moving_object.transform;

        if (Mathf.Abs(forwardInput) > 0.001f)
        {
            t.Translate(
                0f, 0f,
                forwardInput * forwardSpeed * Time.deltaTime,
                Space.Self);
        }

        if (Mathf.Abs(rotationInput) > 0.001f)
        {
            t.Rotate(
                0f,
                rotationInput * rotationSpeed * Time.deltaTime,
                0f,
                Space.Self);
        }

        if (Mathf.Abs(verticalInput) > 0.001f)
        {
            t.Translate(
                0f,
                verticalInput * verticalSpeed * Time.deltaTime,
                0f,
                Space.World);
        }
    }

    private Vector2 ApplyDeadzone(Vector2 input)
    {
        return new Vector2(
            Mathf.Abs(input.x) < thumbstickDeadzone ? 0f : input.x,
            Mathf.Abs(input.y) < thumbstickDeadzone ? 0f : input.y
        );
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void board_saucer()
    {
        if (saucer_model != null)
            saucer_model.SetActive(true);

        isSaucerActive = true;
    }

    public void leave_saucer()
    {
        isSaucerActive = false;

        if (saucer_model != null)
            saucer_model.SetActive(false);
    }
}