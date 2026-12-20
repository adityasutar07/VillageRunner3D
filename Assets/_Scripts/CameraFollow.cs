using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4.5f, -7.5f);
    public float smoothSpeed = 10f;

    void LateUpdate()
    {
        if (target == null) return;

        // Smooth ONLY the X lane shift — lock Z directly to the player so there is zero forward jitter
        float smoothX = Mathf.Lerp(transform.position.x, target.position.x * 0.6f + offset.x, smoothSpeed * Time.deltaTime);

        transform.position = new Vector3(
            smoothX,
            offset.y,
            target.position.z + offset.z
        );
    }
}