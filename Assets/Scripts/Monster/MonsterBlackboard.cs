using UnityEngine;
using UnityEngine.AI;
public class MonsterBlackboard : MonoBehaviour, IDestination
{
    [field: SerializeField] public PlayerLight LastSeenPlayer { get; set; }
    [field: SerializeField] public IDestination Destination { get; set; }
    [field: SerializeField] public bool HasDestination { get; set; }
    [SerializeField, Min(0)] private float walkRadius = 5f;
    public Vector3 Position { get; private set; }
    public bool IsAvailable => isActiveAndEnabled;
    private NavMeshPath path;
    private void Awake()
    {
        //https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/ai/navmesh/calculatepath
        path = new NavMeshPath();
    }

    private void Update()
    {
    }
    public void GoToRandomDestination()
    {
        //https://discussions.unity.com/t/how-to-get-a-random-point-on-navmesh/73440/2
        //https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/ai/navmesh/sampleposition
        Vector3 randomPosition = transform.position + Random.insideUnitSphere * walkRadius;

        if (NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, walkRadius, NavMesh.AllAreas))
        {
            //https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/ai/navmesh/calculatepath
            bool pathFound = NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, path);

            //https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/ai/navmeshagent/pathstatus
            if (pathFound && path.status == NavMeshPathStatus.PathComplete)
            {
                Position = hit.position;
                Destination = this;
                HasDestination = true;
                return;
            }

            HasDestination = false;
        }
    }
}