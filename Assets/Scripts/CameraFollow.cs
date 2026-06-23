using UnityEngine;

/*
 * CameraFollow
 * Creates a smooth third-person camera that follows
 * the rover while maintaining a fixed offset.
 */


public class CameraFollow : MonoBehaviour
{
    // object the camera will follow
    [SerializeField]
    private Transform target;

    // controls how smoothly the camera focuses back to rover
    [SerializeField]
    private Vector3 offset = new Vector3(0, 5, -8);

    // poistion relative to rover
    [SerializeField]
    private float smoothTime = 0.3f;

    // used by SmoothDamp for smoother camera movement
    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        // exit if no target
        if (target == null)
            return;

        // calculates desired positon
        // multiplying by rotation to remain behind rover suring turns
        Vector3 desiredPosition = target.position + target.rotation * offset;

        // move camera towards target position smoothly
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );

        // keep camera focused on rover
        transform.LookAt(target);
    }
}