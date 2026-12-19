using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform[] cameraAngles;

    void Start()
    {
        if (cameraAngles != null && cameraAngles.Length > 0 && cameraAngles[0] != null)
        {
            SetCameraAngle(0);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetCameraAngle(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetCameraAngle(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetCameraAngle(2);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetCameraAngle(3);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SetCameraAngle(4);
        }
    }

    void SetCameraAngle(int index)
    {
        if (cameraAngles == null) return;
        if (index < 0 || index >= cameraAngles.Length) return;
        if (cameraAngles[index] == null) return;

        transform.position = cameraAngles[index].position;
        transform.rotation = cameraAngles[index].rotation;
    }
}