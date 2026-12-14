using UnityEngine;
using UnityEngine.AI;

public class JoseMovement : MonoBehaviour
{
    [SerializeField] private float _radius = 10f;
    [SerializeField] private float _waitTime = 2f;
    [SerializeField] private float _walkSpeed = 1.5f;

    private NavMeshAgent _agent;
    private Animator _animator;
    private Vector3 _initialPosition;
    private float _timer;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _initialPosition = transform.position;
        _agent.speed = _walkSpeed;
        _timer = _waitTime;
    }

    void Update()
    {
        if (!_agent.isOnNavMesh || _agent.pathPending)
            return;

        if (!_agent.hasPath ||
            _agent.remainingDistance <= _agent.stoppingDistance + 0.1f)
        {
            _animator.SetFloat("Speed", 0f);

            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                MoveRandomly();
                _timer = _waitTime;
            }
        }
        else
        {
            _animator.SetFloat("Speed", 1f);
        }
    }

    void MoveRandomly()
    {
        Vector2 random = Random.insideUnitCircle * _radius;

        Vector3 destination = _initialPosition +
            new Vector3(random.x, 0, random.y);

        NavMeshQueryFilter filter = new NavMeshQueryFilter();
        filter.agentTypeID = _agent.agentTypeID;
        filter.areaMask = _agent.areaMask;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(destination, out hit, 2f, filter))
        {
            NavMeshPath path = new NavMeshPath();

            if (_agent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                _agent.SetPath(path);
            }
        }
    }
}
