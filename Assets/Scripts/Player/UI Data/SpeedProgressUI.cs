using UnityEngine;
using UnityEngine.UI;

public class SpeedProgressUI : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] private PlayerHealth playerHealth;

    [Space]

    [Header("UI Elements:")]
    [SerializeField] private Image speedMeterFill;

    [Space]

    [Header("Settings:")]
    [SerializeField] private float fillSpeed = 2f;

    private void Update()
    {
        if (playerHealth == null || speedMeterFill == null) return;
        

        // Get current speed progress (0 - 1).
        float targetProgress = playerHealth.GetSpeedClearProgress();

        // Smoothly update the meter.
        speedMeterFill.fillAmount = Mathf.MoveTowards
        (
            speedMeterFill.fillAmount,
            targetProgress,
            fillSpeed * Time.deltaTime
        );
    }
}
