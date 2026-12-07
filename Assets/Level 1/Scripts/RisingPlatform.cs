using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RisingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    [Min(.1f)] public float speed = .65f;
    [Min(0)] public float pauseAtEnds = .6f;

    Rigidbody2D body;
    bool movingToB = true;
    float waitUntil;
    public Vector2 TravelVelocity { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (pointA == null || pointB == null)
        {
            enabled = false;
            return;
        }
        body.position = pointA.position;
        waitUntil = Time.time + pauseAtEnds;
    }

    void FixedUpdate()
    {
        TravelVelocity = Vector2.zero;
        if (Time.time < waitUntil) return;

        Vector2 target = (movingToB ? pointB : pointA).position;
        Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        TravelVelocity = (next - body.position) / Time.fixedDeltaTime;
        body.MovePosition(next);
        if (next != target) return;

        movingToB = !movingToB;
        waitUntil = Time.time + pauseAtEnds;
    }
}
