
using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    private Transform[] waypoints;
    private float moveSpeed;
    private float rotationSpeed;

    private int currentWaypoint = 0;
    private int direction = 1;

    public void Initialize(Transform[] path, float speed, float rotation)
    {
        waypoints = path;
        moveSpeed = speed;
        rotationSpeed = rotation;

        if (waypoints == null || waypoints.Length < 2)
        {
            Debug.LogWarning("Moving target requires at least 2 waypoints!");
            return;
        }

        transform.position = waypoints[0].position;
        transform.rotation = waypoints[0].rotation;
        currentWaypoint = 1;
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length < 2)
        {
            return;
        }

        Transform destination = waypoints[currentWaypoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            destination.position,
            moveSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            destination.rotation,
            rotationSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destination.position) < 0.01f)
        {
            // Snap to waypoint rotation.
            transform.rotation = destination.rotation;

            // Reverse direction at the ends.
            if (currentWaypoint == waypoints.Length - 1)
            {
                direction = -1;
            }
            else if (currentWaypoint == 0)
            {
                direction = 1;
            }

            currentWaypoint += direction;
        }
    }
}
