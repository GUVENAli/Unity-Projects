using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPhasingController : MonoBehaviour
{
    [SerializeField] private float _forwardOffset = 1f;
    [SerializeField] private float _checkRadius = 1.2f;
    [SerializeField] private LayerMask _passableLayerMask;


    [SerializeField] private float maxMana = 100f;
    [SerializeField] private float wallManaAmount = 10f;

    private float currentMana;


    private InputAction _eAction;

    private void Awake()
    {
        _eAction = new InputAction("Phasing", InputActionType.Button);
        _eAction.AddBinding("<Keyboard>/e");
    }

    private void OnEnable()
    {
        _eAction.Enable();
    } 
    private void OnDisable()
    {
        _eAction.Disable();
    } 
    private void OnDestroy()
    {
        _eAction.Dispose();
    }

    public void UseMana(float currentMana_, float maxMana_)
    {
        GameEvent.RaisePlayerManaChanged(currentMana_, maxMana_);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentMana = maxMana;
        GameEvent.RaisePlayerManaChanged(currentMana, maxMana);
    }

    // Update is called once per frame
    void Update()
    {
        if (!_eAction.WasPressedThisFrame()) return;

        if (currentMana - wallManaAmount >= 0)
        {
            Vector3 targetPos = transform.position + transform.forward * _forwardOffset;
            currentMana = Mathf.Max(0f, currentMana - wallManaAmount);

            bool foundPassableWall = false;

            // E basýlan yerde "NoBot" etiketli bir nesne varsa botu çaðýrma
            foreach (var hit in Physics.OverlapSphere(targetPos, _checkRadius))
            {
                if (hit.CompareTag("NoBot"))
                {
                    GameEvent.RaiseTaskIgnored("Düzeltmeye gerek yok.");
                    UseMana(currentMana, maxMana);
                    return;
                }

                if (hit.CompareTag("Passable"))
                {
                    foundPassableWall = true;
                }
            }

            if (foundPassableWall)
            {
                Collider[] targetPassables = Physics.OverlapSphere(targetPos, _checkRadius, _passableLayerMask);

                if (targetPassables.Length == 0) return;

                if (targetPassables.Length > 0)
                {
                    GameEvent.RaisePassableObjectsTriggered(targetPassables);
                }

                GameEvent.RaiseStatusChanged(targetPos);
                UseMana(currentMana, maxMana);
            }

            else
            {
                UseMana(currentMana, maxMana);
            }

            
        }
        
    }
}
