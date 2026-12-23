using UnityEngine;

public class HiddenItemController : MonoBehaviour
{
    private bool _isFound = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_isFound || !other.CompareTag("Player")) return;

        _isFound = true;
        GameEvent.RaiseGameOver(true); // Kazanma durumuyla oyunu bitir
        gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
