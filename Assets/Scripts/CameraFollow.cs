using UnityEngine;

// Camera smoothly follows the player. Attached to: Cameras/Main Camera
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 6f, -8f);
    public float smoothSpeed = 6f;

    void LateUpdate()
    {
        Vector3 wanted = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, wanted, smoothSpeed * Time.deltaTime);
    }
}
