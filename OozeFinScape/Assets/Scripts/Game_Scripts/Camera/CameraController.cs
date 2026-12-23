using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Hedef")]
    [SerializeField] private Transform _target; // Player objesini buraya sürükleyin

    [Header("Konum ve Açý")]
    [SerializeField] private float _distance = 2.0f; // Karakterden ne kadar arkada duracak
    [SerializeField] private float _height = 2.0f;   // Yerden ne kadar yukarýda (üstte) duracak
    [SerializeField] private float _lookHeight = 2.0f; // Karakterin neresine bakacak (1.2 = göðüs/omuz hizasý)
    [SerializeField] private bool _invertForward = false; // Eðer kamera önden bakýyorsa bunu ÝÞARETLEYÝN

    [Header("Takip Yumuþaklýðý")]
    [SerializeField] private float _smoothSpeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        if (_target == null) return;

        // 1. Karakterin "arka" yönünü belirle
        Vector3 backDirection = _invertForward ? _target.forward : -_target.forward;

        // 2. Kameranýn durmasý gereken kesin nokta: Karakterin pozisyonu + Arkaya mesafe + Yukarýya yükseklik
        Vector3 desiredPosition = _target.position + (backDirection * _distance) + (Vector3.up * _height);

        // 3. Kamerayý yumuþakça o noktaya götür
        transform.position = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime);

        // 4. Kamerayý karakterin ayaklarýna deðil, göðüs/omuz hizasýna baktýr (alttan bakmayý önler)
        Vector3 lookTarget = _target.position + (Vector3.up * _lookHeight);
        transform.LookAt(lookTarget);
    }
}
