using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.15f;

    private float offsetX;
    private float velocityX;

    void Start()
    {
        if (target != null)
        {
            offsetX = transform.position.x - target.position.x;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = transform.position;

        position.x = Mathf.SmoothDamp(
            position.x,
            target.position.x + offsetX,
            ref velocityX,
            smoothTime
        );

        transform.position = position;
    }
}
