using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class Character : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    private bool isMoving = false;

    void Update()
    {
        if(!agent.pathPending || !isMoving) return;
        if( agent.remainingDistance <= agent.stoppingDistance) 
            isMoving = false;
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
    
        isMoving = agent.SetPath(path);
    }
}