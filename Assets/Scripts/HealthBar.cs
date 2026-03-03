using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private void Update()
    {
        Slider slider = GetComponent<Slider>();
        slider.value = GetComponentInParent<HealthManager>().curHealth; // Get the current health, and set the slider value to it.
        slider.maxValue = GetComponentInParent<HealthManager>().maxHealth; // Set the max value of the slider, to the max health of the player.

        if (GetComponentInParent<PlayerController>().isFlipped) // Check if the player is flipped.
            slider.SetDirection(Slider.Direction.RightToLeft, false); // If the player is flipped, make the health bar fill in the opposite direction.
        else
            slider.SetDirection(Slider.Direction.LeftToRight, false);
    }
}