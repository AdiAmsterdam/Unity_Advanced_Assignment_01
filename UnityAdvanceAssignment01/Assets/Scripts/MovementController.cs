using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [SerializeField] private NavMeshSurface surface;
    [SerializeField] private Character selectedCharacter;

    [SerializeField] private float sampleRadius = 2.0f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Camera mainCamera;
    
    private Vector2 mousePosition;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (TryGetNavMeshPosition(out Vector3 targetPosition))
            {
                if(selectedCharacter) 
                    selectedCharacter.SelectMovingPoint(targetPosition);
            }
        }

        if (Input.GetMouseButtonDown(0))
            if(selectedCharacter && !selectedCharacter.IsMoving) 
                selectedCharacter.CallCompanion();
    }

    private bool TryGetNavMeshPosition(out Vector3 navMeshPoint)
    {
        navMeshPoint = Vector3.zero;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit physicsHit, Mathf.Infinity, groundLayer))
        {
            if (NavMesh.SamplePosition(physicsHit.point, out NavMeshHit navHit, sampleRadius, NavMesh.AllAreas))
            {
                navMeshPoint = navHit.position;
                return true;
            }
        }
        return false;
    }
}

