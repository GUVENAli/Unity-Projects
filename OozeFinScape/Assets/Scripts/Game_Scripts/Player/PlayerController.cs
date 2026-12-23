using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterController _controller;
    [SerializeField] private float _walkSpeed = 4f;
    [SerializeField] private float _sprintSpeed = 7f;
    [SerializeField] private float _jumpHeight = 1.5f;
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundDistance = 0.25f;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField, Range(0f, 1f)] private float _airControlMultiplier = 0.2f; // 0 = hiç kontrol yok, 1 = tam kontrol
    [SerializeField] private float _rotationSpeed = 7f;

    private Vector3 _currentHorizontalVelocity;

    private Vector2 _moveInput;

    private Vector3 _verticalVelocity;

    private bool _isGrounded;

    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;

    public bool IsGrounded => _isGrounded;
    public float CurrentAnimSpeed { get; private set; }

    private void Reset()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Awake()
    {
        if (_controller == null)
        {
            _controller = GetComponent<CharacterController>();
        }

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/s")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/a")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/d")
            .With("Right", "<Keyboard>/rightArrow");

        moveAction.AddBinding("<Gamepad>/leftStick");

        sprintAction = new InputAction("Sprint", InputActionType.Button);
        sprintAction.AddBinding("<Keyboard>/leftShift");
        sprintAction.AddBinding("<Gamepad>/leftStickPress");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        sprintAction.Enable();
        jumpAction.Enable();
    }
    private void OnDisable()
    {
        moveAction.Disable();
        sprintAction.Disable();
        jumpAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        sprintAction?.Dispose();
        jumpAction?.Dispose();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleGroundCheck();

        HandleInputAction();

        HandleHorizontalMovement();

        Jump();

        HandleGravity();

        
    }

    private void HandleInputAction()
    {

        Vector2 actionInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        _moveInput = actionInput;
        
    }


    private void HandleGroundCheck()
    {
        Vector3 checkPosition = _groundCheck != null ? _groundCheck.position : transform.position;

        _isGrounded = Physics.CheckSphere(checkPosition, _groundDistance, _groundMask);
        if (_isGrounded && _verticalVelocity.y < 0f)
        {
            _verticalVelocity.y = -2f;
        }
        Debug.Log($"Grounded: {IsGrounded}, {_isGrounded}");
    }

    private void HandleHorizontalMovement()
    {
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 targetDirection = (camRight * _moveInput.x + camForward * _moveInput.y).normalized;

        //Vector3 moveDirection = (transform.right * _moveInput.x + transform.forward * _moveInput.y);

        bool isMoving = _moveInput.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            // EÐER GERÝYE BASILIYORSA (_moveInput.y < 0) DÖNME, SADECE GERÝ GÝT
            // Ýleri veya saða/sola basýlýyorsa yüzünü gittiði yöne çevir
            if (_moveInput.y >= -0.01f && targetDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }
            else if (_moveInput.y < -0.01f)
            {
                // Geri giderken yüzü kameranýn baktýðý ileri yönde sabit kalsýn (geri geri yürüsün)
                Vector3 lookForward = (camForward + camRight * _moveInput.x).normalized;
                if (lookForward.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(lookForward);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
                }
            }
        }

        bool isKeyboardSprinting = sprintAction != null && sprintAction.IsPressed();

        bool isSprinting = isMoving && isKeyboardSprinting;

        float currentSpeed = isSprinting ? _sprintSpeed : _walkSpeed;

        Vector3 targetVelocity = targetDirection * currentSpeed;

        if (_isGrounded)
        {
            _currentHorizontalVelocity = targetVelocity;
            
        }
        else
        {
            _currentHorizontalVelocity = Vector3.Lerp(_currentHorizontalVelocity, targetVelocity, _airControlMultiplier * 5f * Time.deltaTime);
        }

        if (!isMoving)
        {
            CurrentAnimSpeed = 0f; // Durma (Idle)
        }
        else
        {
            CurrentAnimSpeed = isSprinting ? 1f : 0.5f; // Koþma (Run) veya Yürüme (Walk)
        }

        _controller.Move(_currentHorizontalVelocity * Time.deltaTime);
    }

    private void HandleGravity()
    {
        _verticalVelocity.y += _gravity * Time.deltaTime;
        _controller.Move(_verticalVelocity * Time.deltaTime);
    }

    private void Jump()
    {
        
        if (_isGrounded && jumpAction.WasPressedThisFrame())
        {
            
            _verticalVelocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }
}
