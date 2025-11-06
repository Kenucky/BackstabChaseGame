using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerBackstab : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    [Header("Backstab Settings")]
    public float backstabRange = 2f;
    [Range(0.5f, 1f)]
    public float backstabDotThreshold = 0.7f;

    [Header("UI Feedback")]
    public TextMeshProUGUI feedbackText;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (feedbackText != null)
            feedbackText.text = "";
    }

    void Update()
    {
        HandleMovement();
        HandleAttack();
    }

    void HandleMovement()
    {
        // Ground check
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Movement input
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Jump (only when grounded)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryBackstab();
        }
    }

    void TryBackstab()
    {
        // Find all enemies in the scene
        EnemyBackstabTarget[] enemies = FindObjectsOfType<EnemyBackstabTarget>();

        EnemyBackstabTarget closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        // 🔹 Find the closest enemy within range
        foreach (EnemyBackstabTarget enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= backstabRange && distance < closestDistance)
            {
                closestEnemy = enemy;
                closestDistance = distance;
            }
        }

        // 🔹 No enemies nearby
        if (closestEnemy == null)
        {
            if (feedbackText != null)
                feedbackText.text = "No enemy nearby to backstab!";
            return;
        }

        // 🔹 Direction and dot product check
        Vector3 toPlayer = (transform.position - closestEnemy.transform.position).normalized;
        Vector3 enemyForward = closestEnemy.transform.forward;
        float dot = Vector3.Dot(enemyForward, toPlayer);

        if (dot > backstabDotThreshold)
        {
            if (feedbackText != null)
                feedbackText.text = "Backstab Successful!";
            closestEnemy.Die();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "Attack Failed — Not Behind Enemy!";
        }
    }
}
