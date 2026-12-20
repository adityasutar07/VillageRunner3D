using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4.5f, -7.5f);
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // Follow player's Z forward and smoothly track X lane shifts
        Vector3 desiredPosition = new Vector3(
            target.position.x * 0.6f + offset.x,
            offset.y,
            target.position.z + offset.z
        );

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}