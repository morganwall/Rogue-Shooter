using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelTimer : MonoBehaviour
{
    public bool enabled = true;
    public float curTime = 0.0f; // In Seconds.
    [SerializeField] private Text Target; // First target.

    private void Start()
    {
        // Set text position on start, as Unity is bad and won't save the text location for some reason.
        Target.rectTransform.SetLocalPositionAndRotation(new Vector3(0.0f, (Screen.height / 2) - (Target.rectTransform.sizeDelta.y / 2), 0.0f), Target.rectTransform.rotation);
    }

    private void Update()
    {
        if (!enabled) // Check if the level timer is disabled. If it is, return from the function.
            return;

        curTime += Time.deltaTime;
        Target.text = formatTime(curTime);
    }

    // Format time into minutes and seconds.
    private string formatTime(float time)
    {
        return string.Format("{00:00}:{01:00}", Mathf.FloorToInt(time / 60), Mathf.FloorToInt(time % 60)); // Get minutes by dividing time by 60, and get remaining seconds by getting the remainder of dividing by 60. Then format.
    }
}
