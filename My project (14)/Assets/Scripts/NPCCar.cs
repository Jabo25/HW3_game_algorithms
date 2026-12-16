// ISTA 425 / INFO 525 Algorithms for Games
//
// Sample code file

using UnityEngine;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
// using System.Collections.Generic;


// public Transform centerOfMass;
// public Transform wheelLeftFront;
// public Transform wheelRightFront;
// public Transform wheelLeftBack;
// public Transform wheelRightBack;

// public float motorTorque = 200f;
// public float breakForce = 700f;
// public float maxSteer = 20f;

// public float moveInput;
// public float steerInput;
// public bool brakeInput;
// private float currentBreakForce;
// private float currentSteerAngle;

// private void FixedUpdate()
// public abstract void SetInputs();
// public void HandleMotor()
// public void ApplyBreaking()
// public void HandleSteering()
// public void UpdateWheels()
// public void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)


// To Do:

//  1. Place control points in Unity for the track (4+ per segment)             
//  2. Finish SplineMove.cs — implement the Update() loop                       
//  3. Make NPCCar.cs work — attach a spline to the red car, use SplineMove or  
//     similar to move it                                                       
//  4. Wire up MiniMap icons — update MapObject.cs to project 3D positions to   
//     2D map                                                                   
//  5. Pick 1 choice upgrade — don't try all 3                                  

//  The spline files are useful but incomplete. You need to finish the walking  
//  logic in SplineMove.cs and connect it to NPCCar.                            




// car npc left right, center inputs
public class NPCCar : Car
{
    public GameObject waypoints; //this will
    public bool startedRace = false;
    public List<GameObject> waypointList;
    private int firstIndex = 0;
    float u = 0.0f;//stores position on spline 
    private Rigidbody rb;
    public float steeringResponse = 5f;
    public float lookAheadMin = 6f;
    public float lookAheadMax = 14f;

   [Tooltip("Set NPC max speed")]
    [Range(0f, 10f)] // Adjust the minimum and maximum values as needed
    public float NPCSpeed = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }


    public List<GameObject> getWaypoints(){
        List<GameObject> waypointList = new List<GameObject>();
        // foreach (Transform waypoint in waypoints.transform){
            foreach (Transform waypoint in waypoints.transform){
            waypointList.Add(waypoint.gameObject);
            
            
        }
        return waypointList;
    }
    

    //gets length estimated of the spline
    public float getLength(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float length = 0f;
        Vector3 previousPosition = EvalSpline(0f, p0, p1, p2, p3);

        for (float u = 0.1f; u <= 1.0f; u += 0.1f)
        {
            Vector3 currentPosition = EvalSpline(u, p0, p1, p2, p3);
            length += Vector3.Distance(previousPosition, currentPosition);
            previousPosition = currentPosition;
        }

        return length;
    }


    public float getU(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        Vector3 carPos = transform.position;
        carPos.y = 0f;

        float closestU = u;
        float closestDistance = float.MaxValue;
        float startU = Mathf.Max(0f, u - 0.05f);

        for (float testU = startU; testU <= 1f; testU += 0.01f)
        {
            Vector3 splinePosition = EvalSpline(testU, p0, p1, p2, p3);
            splinePosition.y = 0f;
            float distance = Vector3.Distance(carPos, splinePosition);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestU = testU;
            }
        }

        return closestU;
    }

    Vector3 GetLookAheadPoint(float lookAheadMeters)
    {
        int idx = firstIndex;
        float localU = u;
        float remaining = lookAheadMeters;

        while (idx + 3 < waypointList.Count)
        {
            Vector3 a = waypointList[idx].transform.position;
            Vector3 b = waypointList[idx + 1].transform.position;
            Vector3 c = waypointList[idx + 2].transform.position;
            Vector3 d = waypointList[idx + 3].transform.position;

            float segLen = Mathf.Max(0.001f, getLength(a, b, c, d));
            float distLeftOnSegment = (1f - localU) * segLen;

            if (remaining <= distLeftOnSegment)
            {
                float du = remaining / segLen;
                return EvalSpline(Mathf.Clamp01(localU + du), a, b, c, d);
            }

            remaining -= distLeftOnSegment;
            idx++;
            localU = 0f;

            if (idx + 3 >= waypointList.Count)
                return EvalSpline(1f, a, b, c, d);
        }

        Vector3 p0 = waypointList[firstIndex].transform.position;
        Vector3 p1 = waypointList[firstIndex + 1].transform.position;
        Vector3 p2 = waypointList[firstIndex + 2].transform.position;
        Vector3 p3 = waypointList[firstIndex + 3].transform.position;
        return EvalSpline(Mathf.Clamp01(u), p0, p1, p2, p3);
    }

    public float CalculateMoveInput(Vector3 targetPosition, Vector3 currentPosition, float NPCSpeed)
    {
        Vector3 toTarget = targetPosition - currentPosition;
        toTarget.y = 0f;
        if(rb.velocity.y < -1.5f && rb.velocity.x > 17.5f){
            Debug.Log("rb.velocity.y " + rb.velocity.y + " Newton Meters");
            return -10000.0f;
        }



        float angle = Vector3.SignedAngle(transform.forward, toTarget, Vector3.up);
        if (40f < Mathf.Abs(angle))
        {
            return 0.1f;
        }
        if (30f < Mathf.Abs(angle))
        {
            return 0.3f;
        }
        if (20f < Mathf.Abs(angle))
        {
            return 0.5f;
        }
        if (10f < Mathf.Abs(angle))
        {
            return 1f;
        }
        return NPCSpeed;
    }
    public float calculateSteerInput(
        Vector3 targetPosition,
        Vector3 currentPosition,
        Vector3 forwardDirection)
    {
        Vector3 directionToTarget = targetPosition - currentPosition;
        directionToTarget.y = 0f;
        forwardDirection.y = 0f;

        if (directionToTarget.sqrMagnitude < 0.0001f ||
            forwardDirection.sqrMagnitude < 0.0001f)
        {
            return 0f;
        }

        float angle = Vector3.SignedAngle(
            forwardDirection,
            directionToTarget,
            Vector3.up
        );

        return Mathf.Clamp(angle / 45f, -1.0f, 1.0f);
    }



    
    public bool calculateBrakeInput(float currentSpeed, Vector3 targetPosition)
    {
        Vector3 toTarget = targetPosition - transform.position;
        toTarget.y = 0f;

        float angle = Vector3.SignedAngle(transform.forward, toTarget, Vector3.up);
        float speed = rb.velocity.magnitude;
        

        // if(rb.velocity.y < -.3f){
        //     Debug.Log("rb.velocity.y " + rb.velocity.y + " Newton Meters");
        //     return true;
        // }
        if (40f < Mathf.Abs(angle) && speed > 12f) return true;
        if (30f < Mathf.Abs(angle) && speed > 16f) return true;
        if (20f < Mathf.Abs(angle) && speed > 32f) return true;
        if (10f < Mathf.Abs(angle) && speed > 48f) return true;
        if (speed > 16f)
            return true;

        return false;
    }

    public Vector3 EvalSpline(float u, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
{
    float u2 = u * u;
    float u3 = u2 * u;

    Vector3 pos = 0.5f * (
        (2f * p1) +
        (-p0 + p2) * u +
        (2f * p0 - 5f * p1 + 4f * p2 - p3) * u2 +
        (-p0 + 3f * p1 - 3f * p2 + p3) * u3
    );

    return pos;
}

    // file for car controler
    public override void SetInputs()
    {   
        //  get waypoints and pop most recent 4 off of the list
        //get spline
        //check if waypoint is passed
                    //pop off if passed
                    //continue moving if not passed




        // gets waypoints set
        if(!startedRace){
            waypointList = getWaypoints();
            startedRace = true;
        }

        Vector3 p0;
        Vector3 p1;
        Vector3 p2;
        Vector3 p3;

        bool finished = false;
        //get the 4 points needed on the vector
        if(firstIndex+4 < waypointList.Count && u >=0.8f){
            firstIndex++;
        }

        //set points for component
        p0 = waypointList[firstIndex].transform.position;
        p1 = waypointList[firstIndex + 1].transform.position;
        p2 = waypointList[firstIndex + 2].transform.position;
        p3 = waypointList[firstIndex + 3].transform.position; 

        //get u
        // Vector3 position = spline.GetPosition(u);
        // Vector3 position  = EvalSpline(Mathf.Clamp01(u + 0.15f), p0, p1, p2, p3);//EvalSpline(u,  p0, p1, p2, p3);

        // Vector3 position = EvalSpline(Mathf.Clamp01(u + 0.15f), p0, p1, p2, p3);
        float len = getLength(p0, p1, p2, p3);
        
        //calculate the new val for U
        // u = spline.GetComponent<CatmullRom>(u);
        // u = getU(p0, p1, p2, p3);


        u = getU(p0, p1, p2, p3);

        if (u >= 0.95f && firstIndex + 4 < waypointList.Count)
        {
            firstIndex++;
            u = 0f;

            p0 = waypointList[firstIndex].transform.position;
            p1 = waypointList[firstIndex + 1].transform.position;
            p2 = waypointList[firstIndex + 2].transform.position;
            p3 = waypointList[firstIndex + 3].transform.position;
        }

        float lookAheadMeters = Mathf.Clamp(
            rb.velocity.magnitude * 0.45f,
            lookAheadMin,
            lookAheadMax);
        Vector3 position = GetLookAheadPoint(lookAheadMeters);

        if (firstIndex + 4 >= waypointList.Count && u <= 0.6f)
        {
            moveInput = 0.0f;
            steerInput = 0.0f;
            brakeInput = false;
        }
        else
        {
            moveInput = CalculateMoveInput(position, transform.position, rb.velocity.magnitude);
            float targetSteerInput = calculateSteerInput(position, transform.position, transform.forward);
            steerInput = Mathf.MoveTowards(
                steerInput,
                targetSteerInput,
                Mathf.Max(0f, steeringResponse) * Time.fixedDeltaTime);
            brakeInput = calculateBrakeInput(rb.velocity.magnitude, position);
        }

        
    }



// controlPointsList	Stores waypoint references
// resolution	Controls drawing approximation detail
// DisplaySpline()	Draws spline line segments
// OnDrawGizmos()	Displays spline in Scene view
// GetPosition(u)	Retrieves a position along the spline
// EvalSpline(...)	Performs the actual spline calculation
}

