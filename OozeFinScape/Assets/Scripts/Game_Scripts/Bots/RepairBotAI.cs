using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RepairBotAI : MonoBehaviour
{
    [Header("Bot Verisi (ScriptableObject)")]
    [SerializeField] private BotSO _botData;

    [Header("Görev ve Engel Ayarlarý")]
    [SerializeField] private LayerMask _wallMask;

    private NavMeshAgent _agent;
    private Vector3 _homePos;
    private readonly Queue<Vector3> _taskQueue = new Queue<Vector3>();

    public bool IsBusy { get; private set; }
    public int PendingTaskCount => _taskQueue.Count + (IsBusy ? 1 : 0); // Elindeki iþ + bekleyen iþ sayýsý

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _homePos = transform.position;

        if (_botData != null)
        {
            gameObject.name = _botData.botName;
            _agent.speed = _botData.moveSpeed;
        }
    }

    // BotManager tarafýndan çaðrýlýr
    public void AssignTask(Vector3 targetPos)
    {
        _taskQueue.Enqueue(targetPos);
        
        if (!IsBusy)
        {
            StartCoroutine(ProcessQueueRoutine());
        }
    }

    private IEnumerator ProcessQueueRoutine()
    {
        IsBusy = true;

        while (_taskQueue.Count > 0)
        {
            Vector3 currentTarget = _taskQueue.Dequeue();
            yield return StartCoroutine(ExecuteSingleTask(currentTarget));
        }

        IsBusy = false;
        _agent.isStopped = false;
        _agent.SetDestination(_homePos);
        
    }

    private IEnumerator ExecuteSingleTask(Vector3 exactTarget)
    {
        NavMeshPath path = new NavMeshPath();
        Vector3 destination = exactTarget;

        if (NavMesh.SamplePosition(exactTarget, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
            destination = hit.position;

        if (_agent.CalculatePath(destination, path) && path.status == NavMeshPathStatus.PathComplete)
        {
            _agent.isStopped = false;
            _agent.SetPath(path);
        }
        else if (NavMesh.SamplePosition(exactTarget, out NavMeshHit closestHit, 15f, NavMesh.AllAreas))
        {
            _agent.isStopped = false;
            _agent.SetDestination(closestHit.position);
        }

        while (_agent.pathPending) yield return null;

        while (_agent.remainingDistance > _agent.stoppingDistance + 0.1f)
        {
            if (_agent.velocity.sqrMagnitude < 0.01f && _agent.remainingDistance < 1f) break;
            yield return null;
        }

        _agent.isStopped = true;

        if (CanWork(exactTarget))
        {
            
            yield return new WaitForSeconds(_botData.workDuration);
            
            GameEvent.RaiseWorkCompleted();
        }
        else
        {
            yield return new WaitForSeconds(_botData.failWaitDuration);
        }
    }

    private bool CanWork(Vector3 target)
    {
        if (Vector3.Distance(transform.position, target) > _botData.stopDistance) return false;

        Vector3 start = transform.position + Vector3.up * 0.5f;
        Vector3 end = target + Vector3.up * 0.5f;
        return !Physics.Linecast(start, end, _wallMask, QueryTriggerInteraction.Ignore);
    }
}
