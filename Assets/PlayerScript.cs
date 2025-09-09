using UnityEngine;
using UnityEngine.SceneManagement; // Required for reloading the scene
using System.Collections.Generic;

public class MazeController : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5.0f;
    public float minDistanceToWall = 0.5f; // How close the player can get to a wall to trigger a reset

    [Header("Game Objects")]
    private List<Transform> walls = new List<Transform>(); // To hold all maze walls

    // --- Unity Lifecycle Methods ---

    void Start()
    {
        // Find all GameObjects in the scene tagged as "Wall"
        // This is an efficient way to set up the maze boundaries
        GameObject[] wallObjects = GameObject.FindGameObjectsWithTag("Wall");
        foreach (GameObject wallObject in wallObjects)
        {
            walls.Add(wallObject.transform);
        }

        Debug.Log("Found " + walls.Count + " walls.");
    }

    void Update()
    {
        // Handle player input and movement
        HandleMovement();

        // After moving, check if the player is now colliding with a wall
        CheckForWallCollision();
    }

    // --- Custom Methods ---

    /// <summary>
    /// Handles player input and applies movement.
    /// </summary>
    private void HandleMovement()
    {
        // Get input from WASD or arrow keys
        float horizontalInput = Input.GetAxis("Horizontal"); // A/D or Left/Right arrows
        float verticalInput = Input.GetAxis("Vertical");   // W/S or Up/Down arrows

        // Calculate the direction of movement based on input for 2D (X and Y axes)
        float moveX = horizontalInput * moveSpeed * Time.deltaTime;
        float moveY = verticalInput * moveSpeed * Time.deltaTime;

        // Calculate the player's new position
        Vector3 currentPosition = transform.position;
        // Note: We use the Z-axis for layering in 2D, so it remains unchanged.
        Vector3 nextPosition = new Vector3(currentPosition.x + moveX, currentPosition.y + moveY, currentPosition.z);

        // Directly update the player's position
        transform.position = nextPosition;
    }

    /// <summary>
    /// Checks if the player is too close to any wall and resets the scene if they are.
    /// </summary>
    private void CheckForWallCollision()
    {
        // Iterate through every wall transform in our list
        foreach (Transform wall in walls)
        {
            // --- Manual 2D Distance Calculation ---
            // We calculate the squared distance to avoid a costly square root operation.
            float diffX = transform.position.x - wall.position.x;
            float diffY = transform.position.y - wall.position.y;

            // (dx^2 + dy^2) gives us the squared distance on the XY plane.
            float squaredDistance = (diffX * diffX) + (diffY * diffY);

            // Compare with the squared minimum distance
            float minSquaredDistance = minDistanceToWall * minDistanceToWall;

            // If we are closer than the minimum allowed distance, reset the scene.
            if (squaredDistance < minSquaredDistance)
            {
                // Get the current scene's name and reload it.
                string currentSceneName = SceneManager.GetActiveScene().name;
                SceneManager.LoadScene(currentSceneName);
                return; // Exit the loop and method after reloading to prevent unnecessary checks.
            }
        }
    }
}

