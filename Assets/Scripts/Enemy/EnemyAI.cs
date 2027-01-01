using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [Header("Refs")]
    public GameObject player;

    [Header("Ranges")]
    public float sightRange = 6f;
    public float attackRange = 1.5f;
    public LayerMask obstacleMask;

    [Header("Speeds")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 5f;

    [Header("Roaming")]
    public float roamRadius = 6f;
    public float roamWaitMin = 1f;
    public float roamWaitMax = 3f;
    public float roamRepathTolerance = 0.5f;

    public float attackCooldown = 1f;
    public SpriteAnimationDriver2D animDriver;

    NavMeshAgent agent;
    float attackTimer;
    Vector2 homePosition;
    float roamWaitTimer;
    float chaseAngleOffset;
    float repathTimer;
    bool waiting;
    float blockedTimer;
    float retryTimer;
    float lastDist;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.stoppingDistance = 0.2f; // ring offset handles distance in Chase
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        agent.radius = GetComponent<CircleCollider2D>().radius * 0.6f;
        agent.avoidancePriority = Random.Range(20, 80);
        chaseAngleOffset = Random.Range(0f, 360f);

        if (animDriver == null)
            animDriver = GetComponentInChildren<SpriteAnimationDriver2D>();

        homePosition = transform.position;
        PickRandomPoint();
        roamWaitTimer = Random.Range(roamWaitMin, roamWaitMax);
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.transform.position);

        switch (currentState)
        {
            case State.Patrol:
                agent.isStopped = false;      // <-- must unstop
                agent.speed = patrolSpeed;
                agent.stoppingDistance = 0.2f;

                if (dist <= sightRange && HasLineOfSight())
                {
                    currentState = State.Chase;
                    break;
                }

                bool hasPath = agent.hasPath && !agent.pathPending;
                bool arrived = hasPath && agent.remainingDistance <= agent.stoppingDistance + 0.05f;

                if (!agent.hasPath && !agent.pathPending)
                    PickRandomPoint(); // safety: got stuck with no path

                if (arrived)
                {
                    roamWaitTimer -= Time.deltaTime;
                    if (roamWaitTimer <= 0f)
                    {
                        PickRandomPoint();
                        roamWaitTimer = Random.Range(roamWaitMin, roamWaitMax);
                    }
                }
                break;

            case State.Chase:
                agent.speed = chaseSpeed;
                agent.stoppingDistance = 0.2f;

                Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)transform.position;
                float distToPlayer = toPlayer.magnitude;

                if (distToPlayer <= attackRange * 1.1f)
                {
                    agent.isStopped = true;
                    waiting = false;
                    currentState = State.Attack;
                    break;
                }

                if (waiting)
                {
                    agent.isStopped = true;
                    retryTimer -= Time.deltaTime;
                    if (retryTimer <= 0f)
                    {
                        waiting = false;
                        agent.isStopped = false;
                        blockedTimer = 0f;
                        lastDist = distToPlayer;
                    }
                }
                else
                {
                    agent.isStopped = false;

                    repathTimer -= Time.deltaTime;
                    if (!agent.hasPath || repathTimer <= 0f)
                    {
                        float ringDist = Mathf.Max(attackRange - 0.2f, 0.7f);
                        Vector2 desired = (Vector2)player.transform.position +
                                          (Vector2)(Quaternion.Euler(0, 0, chaseAngleOffset) * Vector2.right) * ringDist;
                        NavMeshHit hit;
                        Vector2 dest = NavMesh.SamplePosition(desired, out hit, 1.5f, NavMesh.AllAreas)
                            ? (Vector2)hit.position
                            : (Vector2)player.transform.position;
                        agent.SetDestination(dest);
                        repathTimer = 0.25f;
                    }

                    if (distToPlayer < lastDist - 0.02f)
                    {
                        lastDist = distToPlayer;
                        blockedTimer = 0f;
                    }
                    else
                    {
                        blockedTimer += Time.deltaTime;
                        if (blockedTimer > 0.45f)
                        {
                            waiting = true;
                            retryTimer = 0.6f;
                        }
                    }
                }

                if (distToPlayer > sightRange * 1.2f)
                {
                    agent.isStopped = false;
                    waiting = false;
                    currentState = State.Patrol;
                }
                break;

            case State.Attack:
                agent.isStopped = true;
                // ... attack timer / damage ...
                if (dist > attackRange * 1.2f)
                {
                    agent.isStopped = false;
                    currentState = State.Chase;
                }
                break;
        }

        Vector2 animVel;
        if (waiting || currentState == State.Attack)
            animVel = Vector2.zero;
        else
        {
            animVel = agent.velocity;
            if (animVel.sqrMagnitude < 0.01f && agent.desiredVelocity.sqrMagnitude > 0.01f)
                animVel = agent.desiredVelocity;
        }

        if (animDriver != null)
        {
            animDriver.SetVelocity(animVel);

            if (waiting || currentState == State.Attack)
            {
                Vector2 faceDir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
                animDriver.SetFacing(faceDir);
            }
        }
    }

    bool HasLineOfSight()
    {
        Vector2 origin = transform.position;
        Vector2 dir = (Vector2)player.transform.position - origin;
        float dist = dir.magnitude;
        if (dist < 0.001f) return true;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir / dist, dist, obstacleMask);
        return hit.collider == null;
    }

    void PickRandomPoint()
    {
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float randomDist = Random.Range(1f, roamRadius); // avoid picking ~same spot
        Vector2 candidate = homePosition + randomDir * randomDist;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(candidate, out hit, roamRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    
}