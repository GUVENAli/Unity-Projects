using System.Collections.Generic;
using UnityEngine;

public class PassableController : MonoBehaviour
{
    [SerializeField] private Collider _playerCollider;

    private readonly List<Collider> _passableObjects = new List<Collider>();
    private bool _waitingToRestore;

    private void Awake()
    {
        if (_playerCollider == null)
            _playerCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        GameEvent.OnPassableObjectsTriggered += MakePassable;
        GameEvent.OnWorkCompleted += StartRestore;
    }

    private void OnDisable()
    {
        GameEvent.OnPassableObjectsTriggered -= MakePassable;
        GameEvent.OnWorkCompleted -= StartRestore;
    }

    private void MakePassable(Collider[] targets)
    {
        _waitingToRestore = false;

        foreach (var col in targets)
        {
            if (col != null && !_passableObjects.Contains(col))
            {
                _passableObjects.Add(col);
                Physics.IgnoreCollision(_playerCollider, col, true);
            }
        }
    }

    private void StartRestore()
    {
        _waitingToRestore = true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!_waitingToRestore) return;

        // Listeyi sondan baþa gezerek güvenli þekilde temizle
        for (int i = _passableObjects.Count - 1; i >= 0; i--)
        {
            Collider col = _passableObjects[i];

            if (col == null)
            {
                _passableObjects.RemoveAt(i);
                continue;
            }

            // Oyuncunun sýnýrlarý (bounds) nesnenin sýnýrlarýyla kesiþmiyorsa çarpýþmayý geri aç
            if (!_playerCollider.bounds.Intersects(col.bounds))
            {
                Physics.IgnoreCollision(_playerCollider, col, false);
                _passableObjects.RemoveAt(i);
            }
        }

        if (_passableObjects.Count == 0)
            _waitingToRestore = false;
    }
}
