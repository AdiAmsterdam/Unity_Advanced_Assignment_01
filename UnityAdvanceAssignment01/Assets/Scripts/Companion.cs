using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

public class Companion : MonoBehaviour
{
    public UnityAction hasArrived;
    private const string WALKABLE = "Walkable";
    private const string DOG_OBSTACLE = "DogObstacles";
    private const int DOG_WALKABLE_COST = 3;
    private const int DOG_OBSTACLE_COST = 1;
    [SerializeField] private NavMeshAgent agent;
    private bool isMoving = false;

    private Vector3 prevPosition;

    private void Awake()
    {
        prevPosition = transform.position;
        agent.SetAreaCost(NavMesh.GetAreaFromName(WALKABLE), DOG_WALKABLE_COST);
        agent.SetAreaCost(NavMesh.GetAreaFromName(DOG_OBSTACLE), DOG_OBSTACLE_COST);
    }

    void Update()
    {
        //fix the pop up to screen text
        if(agent.path.status == NavMeshPathStatus.PathComplete && prevPosition != transform.position)
        {
            hasArrived.Invoke();
            prevPosition = transform.position;
        }
        if(isMoving && agent.path.status != NavMeshPathStatus.PathComplete) return;
        if( agent.remainingDistance <= agent.stoppingDistance) 
            isMoving = false;
        
    }

    public void GoTo(Vector3 targetPosition)
    {
        isMoving = agent.SetDestination(targetPosition);
    }
}
