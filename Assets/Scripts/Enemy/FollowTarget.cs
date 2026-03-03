using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    public bool follow = true; // Check if the enemy should follow the target.
    public float moveSpeed = 1.0f; // Move speed.
    public Transform target; // Target's transform.
    private Vector2 targetPos = new Vector2(0.0f, 0.0f); // Position of the target.
    private bool isFlipped = false; // Is the player flipped.
    private float xScale; // The original x scale.
    private float xScaleFlipped; // The flipped x scale.

    private void Rotate()
    {
        Vector3 direction = target.position - transform.position; // Get the direction to the target from the enemy.
        direction.Normalize(); // Normalize it.

        if (direction.x < 0.0f && !isFlipped)
        {
            isFlipped = true; // Flip the player direction.
            transform.localScale = new Vector3(xScaleFlipped, transform.localScale.y, transform.localScale.z); // Set localScale.x to negative, which will flip the sprite.
        }
        else if (direction.x > 0.0f && isFlipped)
        {
            isFlipped = false; // Flip the player direction.
            transform.localScale = new Vector3(xScale, transform.localScale.y, transform.localScale.z); // Set localScale.x to negative, which will flip the sprite.
        }
    }

    private void Start()
    {
        xScale = transform.localScale.x;
        xScaleFlipped = -xScale;
    }

    private void Update()
    {
        // Get player location.
        targetPos = target.transform.position;

        if (follow)
            transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime); // Move to target position.

        Rotate();
    }
}
