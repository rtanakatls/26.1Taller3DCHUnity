using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowMovement : MonoBehaviour
{
    [SerializeField] private List<Transform> targets;
    private NavMeshAgent agent;
    private Transform target;

    private void Awake()
    {
        agent= GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if(target==null)
        {
            target = targets[Random.Range(0, targets.Count)];
        }
        agent.SetDestination(target.position);
        if(Vector3.Distance(transform.position, target.position) < 1.5f)
        {
            target = null;
        }
    }
}
