using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class enemy_script : MonoBehaviour
{
    private Vector2 target;
    public Vector2 target1;
    public Vector2 target2;
    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        target = target1;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(transform.position+"   "+target);
        Debug.Log(Vector3.Distance(transform.position, target));
        if (Vector3.Distance(transform.position, target1) < 1f)
        {
            Debug.Log("stigao1");
            target = target2;
        }
        else if (Vector3.Distance(transform.position, target2) < 1f)
        {
            target = target1;
        }

        agent.SetDestination(target);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawSphere(target,0.1f);
        Gizmos.DrawSphere(target1,0.1f);
        Gizmos.DrawSphere(target2,0.1f);
    }
}
