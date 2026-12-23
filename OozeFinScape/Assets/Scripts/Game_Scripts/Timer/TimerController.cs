using System.Collections;
using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    [SerializeField] private float duration = 90f; // 90 saniye
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private AudioClip timesUpSFX;
    private bool playSFX = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CountdownRoutine());    
    }

    private IEnumerator CountdownRoutine()
    {
        float remainingTime = duration;

        while(remainingTime > 0f)
        {
            UpdateTimer(remainingTime);
            yield return null;
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 4f && !playSFX)
            {
                playSFX = true;
                timeText.color = Color.red;
                if (AudioManagerController.Instance != null)
                {
                    AudioManagerController.Instance.PlaySFX(timesUpSFX);
                }
                
            }
        }

        UpdateTimer(0f);
        timeText.color = Color.white;

        GameEvent.RaiseEnemyStart();
        
    }

    private void UpdateTimer(float time)
    {
        if (timeText == null) return;

        time = Mathf.Max(0f, time);

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
