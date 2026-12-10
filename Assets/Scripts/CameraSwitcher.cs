using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    public InputAction cameraSwitch;

    public Camera primaryCamera;
    public Camera secondaryCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraSwitch.Enable();
        primaryCamera.gameObject.SetActive(true);
        secondaryCamera.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (cameraSwitch.WasPressedThisFrame())
        {
            SwitchCameras();
        }
    }

    private void SwitchCameras()
    {
        bool isPrimaryActive = primaryCamera.gameObject.activeSelf;

        primaryCamera.gameObject.SetActive(!isPrimaryActive);
        secondaryCamera.gameObject.SetActive(isPrimaryActive);
    }
}
