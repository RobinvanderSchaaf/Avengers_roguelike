using UnityEngine;

public class SpriteAnimationDriver2D : MonoBehaviour
{
    [SerializeField] float animVelThreshold = 0.05f;
    [SerializeField] float turnHysteresis = 22.5f;

    [Header("Flip stability")]
    [SerializeField] float flipDeadzone = 0.2f;   // ignore |x| below this (near-vertical)
    [SerializeField] float flipHoldTime = 0.1f;   // must hold new facing this long

    Animator anim;
    SpriteRenderer sr;
    Vector2 lastDir = Vector2.down;

    float flipTimer;
    bool pendingFlipLeft;

    void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetVelocity(Vector2 vel)
    {
        bool moving = vel.sqrMagnitude > animVelThreshold * animVelThreshold;

        if (moving)
        {
            Vector2 newDir = Snap8(vel.normalized);
            if (Vector2.Angle(lastDir, newDir) > turnHysteresis)
                lastDir = newDir;

            // Flip logic: only when clearly horizontal, and held long enough.
            float nx = vel.normalized.x;
            if (Mathf.Abs(nx) > flipDeadzone)
            {
                bool wantLeft = nx < 0f;
                if (sr != null && wantLeft != sr.flipX)
                {
                    pendingFlipLeft = wantLeft;
                    flipTimer += Time.deltaTime;
                    if (flipTimer >= flipHoldTime)
                    {
                        sr.flipX = wantLeft;
                        flipTimer = 0f;
                    }
                }
                else flipTimer = 0f;
            }
            else flipTimer = 0f;
        }
        else flipTimer = 0f;

        if (anim != null)
        {
            anim.SetFloat("MoveX", lastDir.x);
            anim.SetFloat("MoveY", lastDir.y);
            anim.SetBool("isMoving", moving);
        }
    }

    public static Vector2 Snap8(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return Vector2.down;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;
        int idx = Mathf.RoundToInt(angle / 45f) % 8;
        float a = idx * 45f * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public void SetFacing(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return;

        Vector2 newDir = Snap8(dir.normalized);
        if (Vector2.Angle(lastDir, newDir) > turnHysteresis)
            lastDir = newDir;

        float nx = dir.normalized.x;
        if (Mathf.Abs(nx) > flipDeadzone)
        {
            bool wantLeft = nx < 0f;
            if (sr != null && wantLeft != sr.flipX)
            {
                pendingFlipLeft = wantLeft;
                flipTimer += Time.deltaTime;
                if (flipTimer >= flipHoldTime)
                {
                    sr.flipX = wantLeft;
                    flipTimer = 0f;
                }
            }
            else flipTimer = 0f;
        }
        else flipTimer = 0f;

        if (anim != null)
        {
            anim.SetFloat("MoveX", lastDir.x);
            anim.SetFloat("MoveY", lastDir.y);
            // isMoving is intentionally left alone
        }
    }
}