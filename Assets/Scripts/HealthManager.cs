using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public float maxHealth = 100.0f; // The object's max health.
    public float curHealth = 100.0f; // The object's current health.
    private bool isPlayer = false; // Is the current object the player.
    private GameObject player; // Player Reference.
    public bool isDead = false; // Is dead check for if the parent is a player. Used for showing the game over screen.

    private void Start()
    {
        curHealth = maxHealth; // Set starting health equal to max health.

        // Check if the parent object is a player or enemy.
        if (gameObject.tag == "Player")
            isPlayer = true;
        else
            isPlayer = false;

        player = GameObject.FindGameObjectWithTag("Player"); // Get the player by tag.
    }

    private void Update()
    {
        if (curHealth <= 0.0f) // If the object is dead.
            KillObj();
    }

    // Do damage on collision. Not using collision enter as I want it to loop;
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isPlayer) // Check that the parent is a player.
        {
            if (collision.gameObject.tag == "Enemy" && curHealth > 0.0f) // Check that the collision is with an enemy, and that the player is above 0.0f health.
                curHealth -= collision.gameObject.GetComponent<EnemyManager>().damage; // Subtract the enemy's damage from current health.
        }
        else if (collision.gameObject.tag == "Bullet") // Check that the collision is with a bullet.
        {
            
            curHealth -= collision.gameObject.GetComponent<BulletManager>().damage; // Subtract the bullet's damage from the curent health.
            Destroy(collision.gameObject); // Destroy the bullet.
        }
    }

    // Kills object. If the object was the player, send the player back to the main menu.
    private void KillObj()
    {
        if (gameObject.tag == "Player")
        {
            gameObject.GetComponent<Animator>().SetBool("IsDead", true); // Set IsDead to true in animation.
            Time.timeScale = 0; // Pause the game.
            isDead = true; // Set isDead to true.
        }
        else if (gameObject.tag == "Enemy")
        {
            player.GetComponent<LevelManager>().UpdateXp(gameObject.GetComponent<EnemyManager>().xpReward); // Call UpdateXp with the xpReward from the enemy.
            Destroy(gameObject); // Destroy the enemy.
        }
    }
}
