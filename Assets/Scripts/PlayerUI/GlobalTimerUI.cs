using System;
using TMPro;
using UnityEngine;

public class GlobalTimerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GlobalTimer timerRef;

    private void Awake()
    {
        GlobalTimer.OnTimerEnded += OnTimerEnd;
    }

    private void OnDestroy()
    {
        GlobalTimer.OnTimerEnded -= OnTimerEnd;
    }

    void Update()
    {
        if (timerRef == null)
        {
            Debug.Log("Timer is null");
            return;
        }

        float currentTime = timerRef.timeSinceStart.Value;
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    void OnTimerEnd()
    {
        timerText.color = new Color(1f, 0.84f, 0f);
    }
}