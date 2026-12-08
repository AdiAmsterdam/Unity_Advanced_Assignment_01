using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class Character : MonoBehaviour
{
    [SerializeField] private Companion companion;
    [SerializeField] private Transform companionPosToPlayer;
    [SerializeField] private NavMeshAgent agent;
    public bool IsMoving{get; private set;}
    void Update()
    {
        if(agent.remainingDistance <= agent.stoppingDistance) 
            IsMoving = false;
        if(!agent.pathPending || !IsMoving) return;
    }

    public void SelectMovingPoint(Vector3 targetPosition)
    {
        NavMeshPath path = new NavMeshPath();
        bool calculated = agent.CalculatePath(targetPosition, path);
        if (!calculated || path.status != NavMeshPathStatus.PathComplete)
        {
            Debug.Log("Cant walk that path");
            return;
        }
    
        IsMoving = agent.SetPath(path);
    }

    public void CallCompanion()
    {
        transform.forward = companion.transform.position - transform.position;
        companion.GoTo(companionPosToPlayer.position);
    }

}