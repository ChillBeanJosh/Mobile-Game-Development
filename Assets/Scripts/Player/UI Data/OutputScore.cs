using System;
using TMPro;
using UnityEngine;

public class OutputScore : MonoBehaviour
{
    [Header("Score Output References: ")]
    [SerializeField] private TextMeshProUGUI scoreOutput;
    [SerializeField] private TextMeshProUGUI peakSpeedOutput;
    [SerializeField] private TextMeshProUGUI totalCurrency;

    private const string MoneySaveKey = "TotalMoney";

    private void Start()
    {
        //Retrieve Stats Saved:
        float finalScore = PlayerPrefs.GetFloat("LastRunScore", 0f);
        float peakSpeed = PlayerPrefs.GetFloat("LastRunPeakSpeed", 0f);
        float totalMoney = PlayerPrefs.GetFloat(MoneySaveKey, 0f);

        //Assign Stats Saved:
        if (scoreOutput != null) scoreOutput.text = $"{finalScore:F0}";
        if (peakSpeedOutput != null) peakSpeedOutput.text = $"{peakSpeed:F1}";
        if (totalCurrency != null) totalCurrency.text = $"{totalMoney:F0}";      
    }
}
