using UnityEngine;

/// <summary>
/// Makes a sea creature patrol around its start position and chase the submarine when it sees it close.
/// Walking creatures (crabs) stick to the floor; swimming creatures move freely. Both turn back at walls,
/// which are found with raycasts against the "Floor" layer.
/// </summary>
public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private bool walksOnGround = true;
    [SerializeField] private float patrolDistance = 6f;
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
        home = transform.position;
        floorMask = LayerMask.GetMask("Floor");

        if (walksOnGround && Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit ground, 12f, floorMask, QueryTriggerInteraction.Ignore))
        {
            groundOffset = transform.position.y - ground.point.y;
        }
    }

    /// <summary>
    /// Called by the EnemySpawner when the creature is taken from the pool.
    /// </summary>
    public void SetHome(Vector3 position)
    {
        transform.position = position;
        home = position;
        chasing = false;
    }

    void Update()
    {
        if (player == null) return;

        ProcessChaseState();

        if (walksOnGround)
        {
            MoveOnGround();
        }
        else
        {
            Swim();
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

        bool wallAhead = IsTouchingWall(new Vector3(position.x, position.y + 0.8f, 0f), Vector3.right * direction, step + 1.2f);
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
    /// Swims towards the patrol point or the submarine, turning back at walls.
    /// </summary>
    private void Swim()
    {
        Vector3 goal = chasing ? player.position : home + Vector3.right * (patrolDirection * patrolDistance * 0.5f);
        goal.z = home.z;
        Vector3 toGoal = goal - transform.position;

        if (toGoal.magnitude < 0.3f)
        {
            TurnAround();
            return;
        }

        Vector3 direction = toGoal.normalized;
        float step = (chasing ? chaseSpeed : patrolSpeed) * Time.deltaTime;

        if (IsTouchingWall(new Vector3(transform.position.x, transform.position.y, 0f), direction, step + 1.6f))
        {
            TurnAround();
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
    /// </summary>
    private void TurnToward(float directionX)
    {
        float wantedTurn = directionX > 0f ? 180f : 0f;
        float newTurn = Mathf.MoveTowards(appliedTurn, wantedTurn, turnSpeed * Time.deltaTime);
        Vector3 pivot = body != null ? body.bounds.center : transform.position;
        transform.RotateAround(pivot, Vector3.up, newTurn - appliedTurn);
        appliedTurn = newTurn;
    }
}
