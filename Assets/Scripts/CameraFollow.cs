
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Follow")]
    public Transform player;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    [Header("Dynamic Zoom")]
    public float normalZoom = 5f;
    public float zoomPerUnitFallen = 0.35f;
    public float maximumExtraZoom = 5f;
    public float zoomSmoothSpeed = 3f;

    private Camera cam;
    private float highestPlayerY;

    private void Start()
    {
        cam = GetComponent<Camera>();

        cam.orthographicSize = normalZoom;

        if (player != null)
        {
            highestPlayerY = player.position.y;
        }
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        highestPlayerY = Mathf.Max(
            highestPlayerY,
            player.position.y
        );

        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        float fallDistance = Mathf.Max(
            0f,
            highestPlayerY - player.position.y
        );

        float extraZoom = Mathf.Clamp(
            fallDistance * zoomPerUnitFallen,
            0f,
            maximumExtraZoom
        );

        float targetZoom = normalZoom + extraZoom;

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            zoomSmoothSpeed * Time.deltaTime
        );
    }
}
