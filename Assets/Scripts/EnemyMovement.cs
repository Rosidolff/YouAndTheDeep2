using UnityEngine;

/// <summary>
/// Moves a sea creature in one of four ways, chosen in the Inspector:
/// ChaseOnGround (crabs walk along the floor and chase the submarine when they see it),
/// ChaseSwimming (seahorses swim after the submarine), Patrol (squids swim back and forth along one axis,
/// without chasing) and Still (puffers and urchins stay in their place).
/// Walls and the floor are found with raycasts against the "Floor" layer.
/// </summary>
public class EnemyMovement : MonoBehaviour
{
    public enum MovementType { ChaseOnGround, ChaseSwimming, Patrol, Still }

    [Header("Movement Settings")]
    [SerializeField] private MovementType movementType = MovementType.ChaseOnGround;
    [SerializeField] private Vector3 patrolAxis = Vector3.right; // Right = left and right, Up = up and down
    [SerializeField] private float patrolDistance = 5f; // How far it goes to each side of its start position
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float chaseSpeed = 2.6f;

    [Header("Detection Settings")]
    [SerializeField] private float groundCheckDistance = 6f;
    [SerializeField] private float detectRadius = 11f;
    [SerializeField] private float loseRadius = 17f;

    [Header("Rotation Settings")]
    [SerializeField] private bool faceMovement = false; // Crabs walk sideways and don't need to turn
    [SerializeField] private float turnSpeed = 240f;

    Transform player;
    Collider body;
    Vector3 home;
    int patrolDirection = 1;
    bool chasing;
    float groundOffset;
    float appliedTurn;
    int floorMask;

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>().transform;
        body = GetComponent<Collider>();
        floorMask = LayerMask.GetMask("Floor");
        groundOffset = body.bounds.extents.y;

        // Walking creatures drop onto the floor below them and stand on it
        if (movementType == MovementType.ChaseOnGround && Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out RaycastHit ground, 40f, floorMask, QueryTriggerInteraction.Ignore))
        {
            transform.position = new Vector3(transform.position.x, ground.point.y + groundOffset, transform.position.z);
        }
        home = transform.position;
    }

    void Update()
    {
        if (player == null) return;

        switch (movementType)
        {
            case MovementType.ChaseOnGround:
                ProcessChaseState();
                MoveOnGround();
                break;
            case MovementType.ChaseSwimming:
                ProcessChaseState();
                Swim();
                break;
            case MovementType.Patrol:
                Patrol();
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Starts chasing when the submarine is close and in sight, and gives up when it gets far.
    /// </summary>
    private void ProcessChaseState()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (chasing && distance > loseRadius)
        {
            chasing = false;
        }
        else if (!chasing && distance < detectRadius && !IsWallBetween())
        {
            chasing = true;
        }
    }

    /// <summary>
    /// Walks along the floor towards the patrol point or the submarine, turning back at walls and edges.
    /// </summary>
    private void MoveOnGround()
    {
        float targetX = chasing ? player.position.x : home.x + patrolDirection * patrolDistance;
        float offset = targetX - transform.position.x;

        if (Mathf.Abs(offset) < 0.2f)
        {
            TurnAround();
            return;
        }

        float direction = Mathf.Sign(offset);
        float step = (chasing ? chaseSpeed : patrolSpeed) * Time.deltaTime;
        Vector3 position = transform.position;

        bool wallAhead = IsTouchingWall(new Vector3(position.x, position.y + 0.3f, 0f), Vector3.right * direction, step + 1.2f);
        Vector3 groundCheck = new Vector3(position.x + direction * (step + 1f), position.y + 2f, 0f);

        if (wallAhead || IsAtEdge(groundCheck, out RaycastHit ground))
        {
            TurnAround();
            return;
        }

        position.x += direction * step;
        position.y = Mathf.MoveTowards(position.y, ground.point.y + groundOffset, 3f * Time.deltaTime);
        transform.position = position;
    }

    /// <summary>
    /// Swims towards the submarine while chasing it, or back home when it has lost it, turning back at walls.
    /// </summary>
    private void Swim()
    {
        Vector3 goal = chasing ? player.position : home;
        goal.z = home.z;
        Vector3 toGoal = goal - transform.position;
        if (toGoal.magnitude < 0.3f) return;

        Vector3 direction = toGoal.normalized;
        float step = (chasing ? chaseSpeed : patrolSpeed) * Time.deltaTime;

        if (IsTouchingWall(new Vector3(transform.position.x, transform.position.y, 0f), direction, step + 1.6f)) return;

        transform.position += direction * step;
        if (faceMovement && Mathf.Abs(direction.x) > 0.05f) TurnToward(direction.x);
    }

    /// <summary>
    /// Swims back and forth along the patrol axis, between the two ends or until it meets a wall.
    /// </summary>
    private void Patrol()
    {
        Vector3 axis = patrolAxis.normalized;
        Vector3 target = home + axis * (patrolDirection * patrolDistance);
        Vector3 toTarget = target - transform.position;

        float step = patrolSpeed * Time.deltaTime;
        Vector3 direction = axis * patrolDirection;

        if (toTarget.magnitude < 0.2f || IsTouchingWall(new Vector3(transform.position.x, transform.position.y, 0f), direction, step + 1.6f))
        {
            patrolDirection = -patrolDirection;
            return;
        }

        transform.position += direction * step;
        if (faceMovement && Mathf.Abs(direction.x) > 0.05f) TurnToward(direction.x);
    }

    private void TurnAround()
    {
        if (!chasing) patrolDirection = -patrolDirection;
    }

    /// <summary>
    /// Checks if there is a wall of the "Floor" layer in the given direction.
    /// </summary>
    private bool IsTouchingWall(Vector3 origin, Vector3 direction, float distance)
    {
        Debug.DrawRay(origin, direction * distance, Color.red);
        return Physics.Raycast(origin, direction, distance, floorMask, QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Checks if there is no floor below the given point, so the creature would fall from an edge.
    /// </summary>
    private bool IsAtEdge(Vector3 origin, out RaycastHit ground)
    {
        Debug.DrawRay(origin, Vector3.down * groundCheckDistance, Color.blue);
        return !Physics.Raycast(origin, Vector3.down, out ground, groundCheckDistance, floorMask, QueryTriggerInteraction.Ignore);
    }

    private bool IsWallBetween()
    {
        Vector3 origin = new Vector3(transform.position.x, transform.position.y, 0f);
        Vector3 toPlayer = new Vector3(player.position.x, player.position.y, 0f) - origin;
        return IsTouchingWall(origin, toPlayer.normalized, toPlayer.magnitude);
    }

    /// <summary>
    /// Turns around its own centre so it doesn't move sideways when it changes direction.
    /// The creature models look to the right (+X) in their prefabs.
    /// </summary>
    private void TurnToward(float directionX)
    {
        float wantedTurn = directionX > 0f ? 0f : 180f;
        float newTurn = Mathf.MoveTowards(appliedTurn, wantedTurn, turnSpeed * Time.deltaTime);
        Vector3 pivot = body != null ? body.bounds.center : transform.position;
        transform.RotateAround(pivot, Vector3.up, newTurn - appliedTurn);
        appliedTurn = newTurn;
    }
}
