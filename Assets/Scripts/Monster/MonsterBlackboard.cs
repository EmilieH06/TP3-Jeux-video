using UnityEngine;
using UnityEngine.AI;
public class MonsterBlackboard : MonoBehaviour, IDestination
{
    [SerializeField] private PlayerLight player;
    [field: SerializeField] public PlayerLight LastSeenPlayer { get; set; }
    [field: SerializeField] public IDestination Destination { get; set; }
    [field: SerializeField] public bool HasDestination { get; set; }
    [SerializeField, Min(0)] private float walkRadius = 5f;
    [SerializeField, Min(0)] private float detectionRadius = 8f;
    [SerializeField, Range(0, 360)] private float fieldOfView = 220f;
    [SerializeField] private LayerMask obstacleLayers;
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
                LookAt(Position);
                return;
            }
        }
        HasDestination = false;
    }

    public void DetectPlayer()
    {
        //https://discussions.unity.com/t/field-of-view-using-raycasting/3096/2

        LastSeenPlayer = null;

        Vector3 direction = player.transform.position - transform.position;

        if (direction.sqrMagnitude > detectionRadius * detectionRadius)
        {
            return;
        }

        if (Vector3.Angle(transform.forward, direction) > fieldOfView / 2f)
        {
            return;
        }

        if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, detectionRadius, obstacleLayers))
        {
            if (hit.transform == player.transform || hit.transform.IsChildOf(player.transform))
            {
                LastSeenPlayer = player;
                LookAt(player.transform.position);
            }
        }
    }

    private void LookAt(Vector3 targetPosition)
    {
        //https://discussions.unity.com/t/how-to-make-an-object-look-at-another-object-over-time/62997

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 25f * Time.deltaTime);
    }
}