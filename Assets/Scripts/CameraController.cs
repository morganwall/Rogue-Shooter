using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float cameraDistance = 5.0f;

    private void Update()
    {
        transform.position = new Vector3(target.transform.position.x, target.transform.position.y, -cameraDistance); // Set the camera to the target's location, with the cameraDistance offset for the Z axis.
    }
}
