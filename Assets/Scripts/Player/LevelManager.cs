using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public int level = 1; // The player's level.
    private int xp = 0; // The player's current xp.
    [SerializeField] private Text levelText; // The level text object.
    [SerializeField] private Text xpText; // The xp text.
    [SerializeField] private int xpNeeded = 10; // The xp needed to level up.

    public void UpdateXp(int newXp) // Update the current xp.
    {
        xp += newXp; // Add the new xp to the current xp.
    }

    private void UpdateLevel() // Check and update the player's level.
    {
        if (xp == xpNeeded) // If xp is divisable by xpNeeded exactly, level the player up.
        {
            level++; // Increment level.
            xp = 0; // Reset the current xp.
            xpNeeded += 5; // Increase the xp needed to level up.

            HealthManager healthManager = gameObject.GetComponentInParent<HealthManager>(); // Get the player's health manager.
            healthManager.maxHealth += 2.5f; // Increase the player's max health.
            healthManager.curHealth = healthManager.maxHealth; // Set the current health to the max health.

            PlayerController playerController = gameObject.GetComponentInParent<PlayerController>(); // Get the player's player controller.
            playerController.moveSpeed += 0.1f; // Increase the player's move speed.

            WeaponController weaponController = gameObject.GetComponentInParent<WeaponController>(); // Get the player's weapon controller.
            weaponController.extraDamage += 5.0f; // Increase the bullet's damage.
            if (weaponController.bulletSpeed < 6.0f) // Check if the bulletSpeed is less than 6. This caps it.
                weaponController.bulletSpeed += 0.5f; // Increase the bullet's speed.
            weaponController.shotCooldown -= 0.01f; // Decrease the shot cooldown.
        }
    }

    private void UpdateText() // Update all text objects.
    {
        levelText.text = level.ToString();
        xpText.text = xp.ToString();
    }

    private void Update()
    {
        UpdateLevel();
        UpdateText();
    }
}
