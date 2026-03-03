using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private GameObject weapon; // Weapon 
    private Transform weaponTransform; // Weapon's transform.
    private Transform weaponTip; // Weapon's tip transofrm.
    [SerializeField] private float weaponOffset = 0.1f; // Distance the weapon if offset from the player.
    [SerializeField] private GameObject bulletObject; // Reference to the object that will be fired.
    public float bulletSpeed = 1.0f; // Bullet speed.
    private bool isFlipped = false; // Check if the weapon sprite is flipped.
    private float lastShotTime = 0.0f; // The time of the last shot.
    public float shotCooldown = 0.5f; // Cooldown between shots.
    private float yScale; // The initial y scale.
    private float xScale; // The initial x scale.
    private float yScaleFlipped; // The flipped y scale.
    private float xScaleFlipped; // The flipped x scale.
    private Vector3 mousePos; // Mouse pos.
    [SerializeField] private GameObject crosshair; // Crosshair object.
    private Animator weaponAnimator; // Weapon's animator.
    private bool doAnimation = false; // Should do animation.
    public float extraDamage = 0.0f; // Extra damage from bullets.

    private void RotateWeapon() // Rotate the weapon around the player to face the mouse.
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); // Get the mouse world pos.
        mousePos.z = 0.0f; // Set the mouse pos z to 0, so that it doesn't effect the weapon offset from the player.

        Vector3 direction = mousePos - transform.position; // Get the direction from the player to the weapon.
        direction.Normalize(); // Normalize the direction value, so that the offset is always constant.

        Vector3 weaponPos = transform.position + direction * weaponOffset; // Get the new weapon pos, and add the weapon offset.

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Get the angle from the player to the mouse.

        weaponTransform.rotation = Quaternion.Euler(new Vector3(0.0f, 0.0f, angle)); // Convert the angle to a quaternion, and set the weapon's rotation to it.

        if (GetComponent<PlayerController>().isFlipped) // Check if player is flipped.
        {
            if (angle > 90.0f || angle < -90.0f)
            {
                weaponTransform.localScale = new Vector3(xScaleFlipped, yScaleFlipped, weaponTransform.localScale.z); // Flip the sprite.
                isFlipped = true;
            }
            else
            {
                weaponTransform.localScale = new Vector3(xScaleFlipped, yScale, weaponTransform.localScale.z); // Keep the sprite the default way.
                isFlipped = false;
            }
        }
        else
        {
            if (angle > 90.0f || angle < -90.0f)
            {
                weaponTransform.localScale = new Vector3(xScale, yScaleFlipped, weaponTransform.localScale.z); // Flip the sprite.
                isFlipped = true;
            }
            else
            {
                weaponTransform.localScale = new Vector3(xScale, yScale, weaponTransform.localScale.z); // Keep the sprite the default way.
                isFlipped = false;
            }
        }

        weaponTransform.position = weaponPos; // Set the position of the weapon.
    }

    private void Shoot() // Shoot a projectile from the weapon.
    {
        doAnimation = true; // Do animation.
        GameObject curBullet = Instantiate(bulletObject, weaponTip.position, weaponTip.rotation); // Spawn a bullet.
        Rigidbody2D curRB = curBullet.GetComponent<Rigidbody2D>(); // Get the rigid body of the current bullet.
        BulletManager bulletManager = curBullet.GetComponent<BulletManager>();
        bulletManager.damage += extraDamage; // Add the extra damage value to the bullet.
        curBullet.transform.rotation = weaponTransform.rotation; // Rotate the current bullet to face the same direction as the weapon.
        if (isFlipped)
            curRB.AddForce(-weaponTip.up * bulletSpeed, ForceMode2D.Impulse); // Add force to the bullet downwards.
        else
            curRB.AddForce(weaponTip.up * bulletSpeed, ForceMode2D.Impulse); // Add force to the bullet upwards.
    }

    private void ManageInput() // Manage inputs.
    {
        if (Input.GetMouseButton(0) && lastShotTime >= shotCooldown) // Check if left mouse is being pressed, and that we're not on shot cooldown.
        {
            Shoot(); // Call shoot function.
            lastShotTime = 0.0f; // Reset shot timer.
        }
    }

    private void MoveCrosshair() // Move the crosshair to the mouse pos.
    {
        crosshair.transform.position = mousePos; // Set the crosshair pos to the mouse pos.
    }

    private void Start()
    {
        weaponTransform = weapon.GetComponent<Transform>(); // Get weapon transform.
        weaponTip = weaponTransform.GetChild(0); // Get weapon transform child at index 0, which will be the first child (the tip).
        yScale = weaponTransform.localScale.y; // Get the initial y scale.
        xScale = weaponTransform.localScale.x; // Get the initial x scale.
        yScaleFlipped = -yScale; // Get the flipped y scale.
        xScaleFlipped = -xScale; // Get the flipped x scale.
        Cursor.visible = false; // Hide the mouse cursor.
        weaponAnimator = weapon.GetComponent<Animator>(); // Get the weapon's animator.
    }

    private void Update()
    {
        weaponAnimator.ResetTrigger("CanShoot"); // Reset the CanShoot trigger.
        lastShotTime += Time.deltaTime; // Increase timer counter.

        RotateWeapon();
        ManageInput();
        MoveCrosshair();

        if (doAnimation)
        {
            weaponAnimator.SetTrigger("CanShoot"); // Trigger CanShoot.
            doAnimation = false;
        }
    }
}
