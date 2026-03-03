using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    [SerializeField] private float lifespan = 3.0f;
    public float damage = 25.0f;
    private void Start()
    {
        Destroy(gameObject, lifespan); // Destroy the bullet after the duration of it's lifespan.
    }
}
