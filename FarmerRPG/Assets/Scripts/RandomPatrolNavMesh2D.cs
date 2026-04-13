using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; // Pour NavMesh 2D

[RequireComponent(typeof(NavMeshAgent))]
public class RandomPatrolNavMesh2D : MonoBehaviour
{
    public Collider2D zone;            // Zone de déplacement
    public float repeatInterval = 10f; // Temps entre chaque nouveau point
    public float pauseTime = 2f;       // Pause après chaque déplacement
    public float agentRadius = 0.5f;   // Gap par rapport aux obstacles

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        // 🔥 Fix : snap sur le NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 5f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
        }

        StartCoroutine(PatrolRoutine());
    }

    IEnumerator PatrolRoutine()
    {
        while (true)
        {
            Vector3 target = GetRandomPointInZone();
            if (target != Vector3.zero)
            {
                agent.SetDestination(target);

                // Attendre que le PNJ atteigne sa destination
                while (agent.pathPending || agent.remainingDistance > 0.1f)
                {
                    // Debug : tracer le chemin
                    if (agent.path != null && agent.path.corners.Length > 1)
                    {
                        for (int i = 0; i < agent.path.corners.Length - 1; i++)
                        {
                            Debug.DrawLine(agent.path.corners[i], agent.path.corners[i + 1], Color.green);
                        }
                    }
                    yield return null;
                }

                // Pause après chaque point
                yield return new WaitForSeconds(pauseTime);
            }

            // Attendre avant de choisir un nouveau point
            yield return new WaitForSeconds(repeatInterval);
        }
    }

    Vector3 GetRandomPointInZone()
    {
        Bounds bounds = zone.bounds;
        Vector3 point = Vector3.zero;
        int attempts = 0;

        do
        {
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float y = Random.Range(bounds.min.y, bounds.max.y);
            point = new Vector3(x, y, 0);
            attempts++;
        }
        while (!zone.OverlapPoint(point) && attempts < 100);

        // Vérifier que le point est atteignable sur le NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(point, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return Vector3.zero; // Si pas trouvé
    }
}