
using UnityEngine;
using UnityEngine.Tilemaps;

public class Patrol_movement : MonoBehaviour
{
    Vector3 position;

    public Vector3 target1;

    public Vector3 target2;

    Vector3 target;

    public float speed;

    [SerializeField] private float _circleRadius;

    [SerializeField] private float _circleDistance;

    [SerializeField] private LayerMask _circleLayerMask;

    private RaycastHit2D[] _circleCollision;

    private float obstacleAvoidanceCooldown;

    private Vector2 obstacleAvoidanceDirection;

    Rigidbody2D rb;

    private Vector2 target_direction;

    public float rotation_speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        _circleCollision = new RaycastHit2D[10];
    }
    void Start()
    {
        position=transform.position;
        rb=GetComponent<Rigidbody2D>();
        target = target1;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        UpdateTargetDirection();
        RotateTowardsTarget();
        SetVelocity();

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        HandleObstacles();
        
    }

    private void UpdateTargetDirection()
    {
        if (transform.position == target1)
        {
            target_direction = target2;
        }
        else if (transform.position == target2)
        {
            target_direction = target1;
        }
    }

    private void RotateTowardsTarget()
    {
        /*if (target == Vector3.zero)
        {
            return;
        }*/

        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, target_direction);
        Quaternion rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotation_speed * Time.deltaTime);
        rb.SetRotation(rotation);
    }

    private void SetVelocity()
    {
        if (target_direction == Vector2.zero)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = transform.up * speed;
        }
    }
    private void HandleObstacles()
    {
        obstacleAvoidanceCooldown -= Time.deltaTime;
        var ContactFilter = new ContactFilter2D();
        ContactFilter.SetLayerMask(_circleLayerMask);

        int numberOfCollisions = Physics2D.CircleCast(
            transform.position,
            _circleRadius,
            transform.up,
            ContactFilter,
            _circleCollision,
            _circleDistance);

        for (int index = 0; index < numberOfCollisions; index++)
        {
            var obstacleCollision = _circleCollision[index];
            if (obstacleCollision.collider.gameObject == gameObject)
            {
                continue;
            }

            if (obstacleAvoidanceCooldown <= 0)
            {
                obstacleAvoidanceDirection = obstacleCollision.normal;
                obstacleAvoidanceCooldown = 0.5f;    
            }

            var targetRotation = Quaternion.LookRotation(transform.forward, obstacleAvoidanceDirection);
            var rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotation_speed * Time.deltaTime);


            target_direction = rotation * Vector2.up;
            break;
        }
    }
}
