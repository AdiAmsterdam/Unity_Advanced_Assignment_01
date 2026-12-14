using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class Character : MonoBehaviour
{
    [SerializeField] private Companion companion;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    
    private const string SLOPED = "Sloped";
    private const int HUMAN_SLOPED_COST = -1;
    
    public bool IsMoving{get; private set;}

    private void Awake()
    {
        agent.SetAreaCost(NavMesh.GetAreaFromName(SLOPED), HUMAN_SLOPED_COST);
    }

    void Update()
    {
        //update speed in animator
        animator.SetFloat("Speed", agent.velocity.magnitude/agent.speed);
        //animator.SetFloat("AnimSpeed", 1+agent.velocity.magnitude/agent.speed);
        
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
        companion.GoTo(transform);
    }

}
