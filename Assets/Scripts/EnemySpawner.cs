using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private Vector3 spawnPosition;
    [SerializeField] private GameObject enemy; // Enemy prefab.
    [SerializeField] private Vector3 enemyScale = new Vector3(1.0f, 1.0f, 1.0f); // Enemy scale.
    [SerializeField] private float enemyMoveSpeed = 2.0f; // Enemy move speed.
    [SerializeField] private Vector2 spawnTime = new Vector2(1.0f, 5.0f); // Spawn time. Is a range as it gets a value between these.
    [SerializeField] private Transform player; // Reference to the player.
    [SerializeField] private GameObject timer; // The level timer.
    private float untilSpawn = 0.0f; // Time until next spawn.

    private void Start()
    {
        spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z); // Position of spawner.

        enemy.GetComponent<FollowTarget>().target = player; // Set player as follow target.
        enemy.GetComponent<FollowTarget>().moveSpeed = enemyMoveSpeed; // Set enemy move speed.
        enemy.GetComponent<SpriteRenderer>().sortingOrder = 11; // Set order so that the enemy is above the tiles.
        enemy.GetComponent<Transform>().localScale = enemyScale; // Scale enemy to desired size.
    }

    private void Update()
    {
        untilSpawn -= Time.deltaTime;

        if (untilSpawn <= 0.0f)
        {
            GameObject curEnemy = Instantiate(enemy, spawnPosition, transform.rotation); // Clones the passed in object, in the case the enemy prefab.
            HealthManager healthManager = curEnemy.GetComponent<HealthManager>();
            healthManager.maxHealth += 10 * (timer.GetComponent<LevelTimer>().curTime / 60); // Divide the current time by 60 to get it in minutes. Scale enemy max health with time.
            healthManager.curHealth = healthManager.maxHealth; // Set the current health equal to the max health.

            untilSpawn = Random.Range(spawnTime.x, spawnTime.y); // Get next spawn time.
        }
    }
}