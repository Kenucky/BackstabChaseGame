using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target; 
    public Vector3 offset = new Vector3(0f, 2f, -4f);

    public float rotateSpeed = 5f;

    public float followSpeed = 10f;

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
        target.Rotate(Vector3.up * mouseX);

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
