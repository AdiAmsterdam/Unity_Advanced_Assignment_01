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
    private const string DOG_MUD = "DogMud";
    private const int DOG_WALKABLE_COST = 3;
    private const int DOG_MUD_COST = 2;
    private const int DOG_OBSTACLE_COST = 1;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    [SerializeField] private float destinationSampleRadius = 5f;
    private static readonly int Speed = Animator.StringToHash("Speed");
    private bool isMoving = false;
    private Transform destinationOwner;

    private void Awake()
    {
        if (TryGetComponent(out NavMeshAgent ownAgent))
            agent = ownAgent;

        if (!animator)
            animator = GetComponentInChildren<Animator>();

        agent.SetAreaCost(NavMesh.GetAreaFromName(WALKABLE), DOG_WALKABLE_COST);
        agent.SetAreaCost(NavMesh.GetAreaFromName(DOG_OBSTACLE), DOG_OBSTACLE_COST);
        agent.SetAreaCost(NavMesh.GetAreaFromName(DOG_MUD), DOG_MUD_COST);
    }

    void Update()
    {
        if (animator)
        {
            float speed = agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
            animator.SetFloat(Speed, speed);
        }

        if (!isMoving || agent.pathPending)
            return;

        if (agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            isMoving = false;
            return;
        }

        if (agent.remainingDistance <= agent.stoppingDistance &&
            agent.velocity.sqrMagnitude < 0.01f)
        {
            isMoving = false;
            if (destinationOwner)
            {
                Vector3 offset = destinationOwner.position - transform.position;
                offset.y = 0f;
                NavMeshAgent ownerAgent = destinationOwner.GetComponent<NavMeshAgent>();
                float arrivalDistance = agent.stoppingDistance + agent.radius + (ownerAgent ? ownerAgent.radius : 0f);
                if (offset.sqrMagnitude <= arrivalDistance * arrivalDistance)
                    hasArrived?.Invoke();
            }
        }
    }

    public void GoTo(Transform owner)
    {
        if (!owner || !agent.isOnNavMesh)
            return;

        var filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (!NavMesh.SamplePosition(owner.position, out NavMeshHit hit, destinationSampleRadius, filter))
            return;

        var path = new NavMeshPath();
        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return;

        isMoving = agent.SetPath(path);
        if (isMoving)
            destinationOwner = owner;
    }
}
