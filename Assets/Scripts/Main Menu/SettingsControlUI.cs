using UnityEngine;
using UnityEngine.UI;

public class SettingsControlUI : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private float minSensitivity = 0.01f;
    [SerializeField] private float maxSensitivity = 2f;
    [SerializeField] private float defaultSensitivity = 1f;

    private const string SensitivityKey = "PlayerSensitivity";

    private void Start()
    {
        //Assign Bounds:
        sensitivitySlider.minValue = minSensitivity;
        sensitivitySlider.maxValue = maxSensitivity;

        //Assign Default:
        float savedSensitivity = PlayerPrefs.GetFloat(SensitivityKey, defaultSensitivity);
        sensitivitySlider.SetValueWithoutNotify(savedSensitivity);

        //Assign Listener:
        sensitivitySlider.onValueChanged.AddListener(SaveSensitivity);
    }

    private void SaveSensitivity(float value)
    {
        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(SaveSensitivity);     
    }
}
