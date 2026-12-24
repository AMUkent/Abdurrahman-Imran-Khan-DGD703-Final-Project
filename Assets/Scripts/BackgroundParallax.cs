
using UnityEngine;

public class BackgroundParallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxEffect = 0.2f;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;

    private void Start()
    {
        startPosition = transform.position;
        cameraStartPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        float distanceX =
            cameraTransform.position.x - cameraStartPosition.x;

        transform.position = new Vector3(
            startPosition.x + distanceX * parallaxEffect,
            startPosition.y,
            startPosition.z
        );
    }
}
