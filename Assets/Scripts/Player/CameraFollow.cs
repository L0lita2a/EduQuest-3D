using UnityEngine;

/// <summary>
/// Top-down follow camera.
/// Mirrors the web version: fixed height and Z, slight X tracking.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;            // Drag Player here in Inspector

    [Header("Position")]
    public float fixedHeight = 8f;
    public float fixedZ = 10f;
    public float xInfluence = 0.1f;   // How much the camera tracks player X
    public float smoothSpeed = 5f;

    [Header("Look-At")]
    public Vector3 lookAtPoint = new Vector3(0f, 0f, -2f);

    // ─────────────────────────────────────────────────────────────────────────
    void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x * xInfluence;
        Vector3 desired = new Vector3(targetX, fixedHeight, fixedZ);

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(lookAtPoint);
    }
}
