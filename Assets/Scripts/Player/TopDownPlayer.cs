using UnityEngine;

public class TopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float accel = 60f;
    public float decel = 80f;
    public float deadzone = 0.5f;
    public float animVelThreshold = 0.05f;

    private Rigidbody2D rb;
    private SpriteAnimationDriver2D animDriver;

    private Vector2 targetPos;
    private bool hasTarget;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetPos = rb.position;
        animDriver = GetComponent<SpriteAnimationDriver2D>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0)) SetTarget();
        animDriver.SetVelocity(rb.linearVelocity);
    }

    void SetTarget()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos = new Vector2(mouseWorld.x, mouseWorld.y);

        if (Vector2.Distance(mousePos, rb.position) > deadzone)
        {
            targetPos = mousePos;
            hasTarget = true;
        }
    }

    void FixedUpdate()
    {
        Vector2 targetVel = Vector2.zero;

        if (hasTarget)
        {
            Vector2 toTarget = targetPos - rb.position;
            if (toTarget.magnitude < deadzone)
                hasTarget = false;
            else
                targetVel = toTarget.normalized * moveSpeed;
        }

        float rate = (targetVel.sqrMagnitude > 0.0001f ? accel : decel) * Time.fixedDeltaTime;
        Vector2 currentVel = rb.linearVelocity; // Unity 2022/2023: rb.velocity
        rb.linearVelocity = Vector2.MoveTowards(currentVel, targetVel, rate);
    }
}