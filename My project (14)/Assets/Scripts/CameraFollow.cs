// ISTA 425 / INFO 525 Algorithms for Games
//
// Sample code file

using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Camera Changes for requirement 1 by Kyle Shreve
    public Transform player;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0f, 5f, -10f);

    [Header("Spring Settings")]
    public float springConstant = 25f;
    public float dampConstant = 10f;

    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float minZoom = 5f;
    public float maxZoom = 25f;

    private Vector3 velocity;
    private float currentZoom;
    private float defaultZoom;

    void Start()
    {
        defaultZoom = offset.magnitude;
        currentZoom = defaultZoom;

        transform.position = player.TransformPoint(offset);
    }

    void Update()
    {
        // Zoom controls
        if (Input.GetKey(KeyCode.KeypadPlus) || Input.GetKey(KeyCode.Equals))
            currentZoom -= zoomSpeed * Time.fixedDeltaTime;

        if (Input.GetKey(KeyCode.KeypadMinus) || Input.GetKey(KeyCode.Minus))
            currentZoom += zoomSpeed * Time.fixedDeltaTime;

        if (Input.GetKeyDown(KeyCode.Backspace))
            currentZoom = defaultZoom;

        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        
    }
    
    void FixedUpdate()
    {
        // Offset relative to car's facing direction
        Vector3 desiredOffset = offset.normalized * currentZoom;

        Vector3 targetPos =
            player.position +
            player.rotation * desiredOffset;

        // Spring physics
        Vector3 displacement = targetPos - transform.position;

        Vector3 acceleration =
            springConstant * displacement -
            dampConstant * velocity;

        velocity += acceleration * Time.fixedDeltaTime;
        transform.position += velocity * Time.fixedDeltaTime;

        // Always look at car
        transform.LookAt(player);
    }
}