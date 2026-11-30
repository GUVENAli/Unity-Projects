using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class WheelCarController : MonoBehaviour
{
    [SerializeField] private WheelCollider frontLeftCollider, frontRightCollider, rearLeftCollider, rearRightCollider;
    [SerializeField] private Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    [SerializeField] private float baseMotorForce = 1800f; // Tork (N/m)
    [SerializeField] private float brakeForce = 3500f;
    [SerializeField] private float baseMaxSteerAngle = 32f; // Tekerleklerin dönebileceði maks derece

    [SerializeField] private InputActionReference moveAction, brakeAction;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private bool _isBraking;

    private float _currentMotorForce;
    private float _currentMaxSteerAngle;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = new Vector3(0f, -0.5f, 0f); // yere yakýn aðýrlýk merkezi

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ApplyCarStats();
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.asset != null)
        {
            moveAction.asset.Enable();
        }
    }

    private void ApplyCarStats()
    {
        if (CarSelectionManager.SelectedCar != null)
        {
            float speedMultipler = Mathf.Lerp(0.75f, 1.5f, CarSelectionManager.SelectedCar.speedStat / 100f);
            float handlingMultipler = Mathf.Lerp(0.8f, 1.35f, CarSelectionManager.SelectedCar.handlingStat / 100f);

            _currentMotorForce = baseMotorForce * speedMultipler;
            _currentMaxSteerAngle = baseMaxSteerAngle * handlingMultipler;
        }
        else
        {
            _currentMotorForce = baseMotorForce;
            _currentMaxSteerAngle = baseMaxSteerAngle;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (moveAction != null) _moveInput = moveAction.action.ReadValue<Vector2>();
        if (brakeAction != null) _isBraking = brakeAction.action.IsPressed();

    }

    private void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        UpdateAllWheelVisiual();
    }

    private void HandleMotor()
    {
        float motorTorque = _isBraking ? 0f : _moveInput.y * _currentMotorForce;

        // arkadan itiþli
        rearLeftCollider.motorTorque = motorTorque;
        rearRightCollider.motorTorque = motorTorque;

        float currentBrake = _isBraking ? brakeForce : 0f;

        frontLeftCollider.brakeTorque = currentBrake;
        frontRightCollider.brakeTorque = currentBrake;
        rearLeftCollider.brakeTorque = currentBrake;
        rearRightCollider.brakeTorque = currentBrake;
    }

    private void HandleSteering()
    {
        float speedFactor = Mathf.Clamp01(_rb.linearVelocity.magnitude / 30f);

        float dynamicSteerAngle = Mathf.Lerp(_currentMaxSteerAngle, _currentMaxSteerAngle * 0.5f, speedFactor);

        float steerAngle = _moveInput.x * dynamicSteerAngle;
        frontLeftCollider.steerAngle = steerAngle;
        frontRightCollider.steerAngle = steerAngle;
    }

    private void UpdateAllWheelVisiual()
    {
        UpdateSingleWheel(frontLeftCollider, frontLeftMesh);
        UpdateSingleWheel(frontRightCollider, frontRightMesh);
        UpdateSingleWheel(rearLeftCollider, rearLeftMesh);
        UpdateSingleWheel(rearRightCollider, rearRightMesh);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelMesh)
    {
        if (wheelCollider == null || wheelMesh == null) return;

        wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);

        wheelMesh.position = pos;
        wheelMesh.rotation = rot;
    }

}
