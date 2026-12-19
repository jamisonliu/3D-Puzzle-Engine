using UnityEngine;

public class FreeCamController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float mouseSensitivity = 2f;

    void Update()
    {
        GameState.isFreeCam = Input.GetKey(KeyCode.LeftShift);
        LookAround();
        Move();
    }

    void LookAround()
    {
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(Vector3.up, mouseX, Space.World);
            transform.Rotate(Vector3.right, -mouseY, Space.Self);
        }
    }

    void Move()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            transform.position += transform.forward * scroll * moveSpeed;

            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            transform.position += (transform.right * h + transform.forward * v)
                                   * moveSpeed * Time.deltaTime;

            if (Input.GetKey(KeyCode.E)) transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.Q)) transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
    }
}