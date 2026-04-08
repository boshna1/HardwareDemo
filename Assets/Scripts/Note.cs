using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Note : MonoBehaviour
{   
    Rigidbody rb;
    public float duration;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        duration = 0.05f;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector3(1 * 14, 0, 0);
    }
}
