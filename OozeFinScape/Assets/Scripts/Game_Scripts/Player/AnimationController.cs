using UnityEngine;

public class AnimationController : MonoBehaviour
{
    private Animator _animator;
    private PlayerController _movement;
    

    private void Awake()
    {
        _animator = GetComponentInParent<Animator>();
        _movement = GetComponentInParent<PlayerController>();
        

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_animator == null || _movement == null) return;
        _animator.SetBool("IsGrounded", _movement.IsGrounded);
        _animator.SetFloat("speed", _movement.CurrentAnimSpeed, 0.1f, Time.deltaTime);
        
    }
}
