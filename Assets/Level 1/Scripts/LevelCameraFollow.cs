using UnityEngine;
using UnityEngine.Serialization;

public class LevelCameraFollow : MonoBehaviour
{
    public Transform target;
    [FormerlySerializedAs("speed")]
    public float cameraSpeed = 6;
    public float minX, maxX, minY, maxY;

    void FixedUpdate()
    {
        if (target == null) return;
        Vector2 next = Vector2.Lerp(transform.position, target.position, Time.deltaTime * cameraSpeed);
        transform.position = ClampPosition(next);
    }

    public void SnapToTarget()
    {
        if (target != null) transform.position = ClampPosition(target.position);
    }

    Vector3 ClampPosition(Vector2 position)
    {
        return new Vector3(Mathf.Clamp(position.x, minX, maxX),
            Mathf.Clamp(position.y, minY, maxY), transform.position.z);
    }
}
