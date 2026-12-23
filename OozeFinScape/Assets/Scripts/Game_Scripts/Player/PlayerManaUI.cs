using UnityEngine;
using UnityEngine.UI;

public class PlayerManaUI : MonoBehaviour
{
    [SerializeField] private Slider manaSlider;

    private void OnEnable()
    {
        GameEvent.OnPlayerManaChanged += UpdateManaBar;
    }

    private void OnDisable()
    {
        GameEvent.OnPlayerManaChanged -= UpdateManaBar;
    }

    private void UpdateManaBar(float currentMana, float maxMana)
    {
        if (manaSlider == null) return;

        manaSlider.maxValue = maxMana;
        manaSlider.value = currentMana;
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
