using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5.0f; // Move speed.
    private Vector2 moveInput = new Vector2(0.0f, 0.0f); // Movement input vector.
    private Rigidbody2D curRB; // The current rigidbody.
    private Animator animator; // The player's animatior.
    private Transform transform; // Player's transform.
    private float xScale; // The initial x scale.
    private float xScaleFlipped; // The flipped x scale.
    public bool isFlipped = false;

    private void GetInput() // Get player movement input.
    {
        // Get movement input.
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
    }

    private void DoMovement() // Move the player.
    {
        Vector3 normalizedMove = new Vector3(moveInput.x, moveInput.y).normalized; // Normalize the movement. Clamps the move speed.
        curRB.transform.position += normalizedMove * moveSpeed * Time.deltaTime; // Set the player's position.
    }

    private void DoAnimation()
    {
        if (moveInput.x != 0.0f || moveInput.y != 0.0f) // Check if the player is moving.
            animator.SetBool("IsMoving", true); // If they are, set IsMoving in the animation to true.
        else
            animator.SetBool("IsMoving", false);

        if (moveInput.x < 0.0f)
        {
            transform.localScale = new Vector3(xScaleFlipped, transform.localScale.y, transform.localScale.z);
            isFlipped = true;
        }
        else if (moveInput.x > 0.0f)
        {
            transform.localScale = new Vector3(xScale, transform.localScale.y, transform.localScale.z);
            isFlipped = false;
        }
    }

    private void Start()
    {
        curRB = GetComponent<Rigidbody2D>(); // Get the player's rigidbody.
        animator = GetComponent<Animator>(); // Get the player's animator.
        transform = GetComponent<Transform>(); // Get the player's transform.

        xScale = transform.localScale.x; // Get the initial x scale.
        xScaleFlipped = -xScale; // Get the flipped x scale.
    }

    private void Update()
    {
        GetInput();
        DoAnimation();
    }

    private void FixedUpdate()
    {
        DoMovement();
    }
}
