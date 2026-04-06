using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using Interaction_system;

namespace NPCs
{
    public enum NpcState
    {
        Patrol,
        Idle
    }

    public class BaseNpc : NetworkInteractable
    {
        [Header("Waypoints")]
        public Transform waypointsParent;    
        public Transform[] waypoints;

        [Header("Idle Settings")]
        public float idleDuration = 3f;

        private int currentWaypoint = 0;
        private NavMeshAgent agent;
        private Animator animator;

        private NpcState currentState = NpcState.Patrol;
        private float idleTimer;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return; // only the server controls AI
            
            if (waypointsParent != null)
            {
                int count = waypointsParent.childCount;
                waypoints = new Transform[count];
                for (int i = 0; i < count; i++)
                {
                    waypoints[i] = waypointsParent.GetChild(i);
                }
            }

            if (waypoints.Length > 0)
            {
                agent.SetDestination(waypoints[currentWaypoint].position);
            }
        }

        void Update()
        {
            if (!IsServer) return;

            switch (currentState)
            {
                case NpcState.Patrol:
                    PatrolUpdate();
                    break;

                case NpcState.Idle:
                    IdleUpdate();
                    break;
            }

            // Update animation based on velocity
            if (animator != null)
            {
                float speed = agent.velocity.magnitude;
                animator.SetBool("IsRunning", speed > 0.1f);
            }
        }

        private void PatrolUpdate()
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                // Go to next waypoint
                currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
                agent.SetDestination(waypoints[currentWaypoint].position);
            }
        }

        private void IdleUpdate()
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                // Return to patrol
                currentState = NpcState.Patrol;
                if (waypoints.Length > 0)
                {
                    agent.isStopped = false;
                    agent.SetDestination(waypoints[currentWaypoint].position);
                }
            }
        }

        // Called when a player interacts
        protected override void HandleInteract(ulong playerId)
        {
            // Stop and idle
            currentState = NpcState.Idle;
            idleTimer = idleDuration;
            agent.isStopped = true;

            Debug.Log($"NPC interacted with by Player {playerId}, entering Idle state");
        }
    }
}
