using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class enemy_script : MonoBehaviour
{
    private Vector2 currentTarget;
    public Vector2[] waypoints;
    int nextWaypoint = 1;
    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        currentTarget = waypoints[0];
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(transform.position+"   "+target);

        if (Vector3.Distance(transform.position, currentTarget) < 1f)
        {
            Debug.Log("Waypoint Reached");
            currentTarget = waypoints[nextWaypoint];
            nextWaypoint++;
        }

        if(nextWaypoint == waypoints.Length)
        {
            nextWaypoint = 0;
        }

        agent.SetDestination(currentTarget);
    }

    void OnDrawGizmos()
    {
        if(waypoints == null)
            return;

        foreach(Vector2 waypoint in waypoints)
        {
            if(waypoint == currentTarget)
            {
                Gizmos.DrawSphere(waypoint,0.3f);
            }
            else
            {
                Gizmos.DrawSphere(waypoint,0.1f);
            }
        }
    }
}
