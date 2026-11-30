using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("target").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null) 
        { 
            agent.SetDestination(target.position);
        }
    }
}
