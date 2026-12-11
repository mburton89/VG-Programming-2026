using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Rabbit : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float wanderRadius = 5f;
    public float changeTargetInterval = 4f;
    public float turnSpeed = 5f;

    [Header("Hopping")]
    public float hopHeight = 1.2f;
    public float gravity = -18f;

    [Header("Idle")]
    public float minIdleTime = 1.5f;
    public float maxIdleTime = 4.0f;

    private CharacterController controller;
    private Vector3 targetPosition;
    private Vector3 verticalVelocity;
    private Vector3 moveDirection;
    private Vector3 startPosition;

    private float timer;
    private float waitTimer;
    private bool isHopping;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
        targetPosition = transform.position;
        ResetIdleTimer();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Ground check and landing reset
        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;

            if (isHopping)
            {
                isHopping = false;
                moveDirection = Vector3.zero;
                ResetIdleTimer();
            }
        }

        // Idle countdown before picking a new hop target
        if (!isHopping && controller.isGrounded)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewTarget();
            }
        }

        // Face movement direction
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
        }

        // Abort current hop if timed out or already at target
        if (isHopping && (Vector3.Distance(FlattenY(transform.position), FlattenY(targetPosition)) < 0.25f || timer >= changeTargetInterval))
        {
            moveDirection = Vector3.zero;
        }

        // Apply gravity and move character
        verticalVelocity.y += gravity * Time.deltaTime;
        Vector3 horizontalVelocity = isHopping ? moveDirection * speed : Vector3.zero;
        Vector3 totalMotion = (horizontalVelocity + verticalVelocity) * Time.deltaTime;

        controller.Move(totalMotion);
    }

    private void PickNewTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        targetPosition = new Vector3(
            startPosition.x + randomCircle.x,
            transform.position.y,
            startPosition.z + randomCircle.y
        );

        Vector3 toTarget = targetPosition - transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.01f)
        {
            moveDirection = toTarget.normalized;
            verticalVelocity.y = Mathf.Sqrt(-2f * gravity * hopHeight);
            isHopping = true;
            timer = 0f;
        }
        else
        {
            ResetIdleTimer();
        }
    }

    private void ResetIdleTimer()
    {
        waitTimer = Random.Range(minIdleTime, maxIdleTime);
        timer = 0f;
    }

    private Vector3 FlattenY(Vector3 v)
    {
        return new Vector3(v.x, 0f, v.z);
    }
}