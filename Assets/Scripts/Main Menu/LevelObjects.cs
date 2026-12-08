using UnityEngine;
using UnityEngine.UI;

public class LevelObjects : MonoBehaviour
{
    [Header("Level Configuration:")]
    [SerializeField] private string sceneName;

    [Space]

    [Header("References:")]
    [SerializeField] private Button button;

    private void Awake()
    {
        // Automatically find Button if not assigned.
        if (button == null) button = GetComponent<Button>();
        if (button == null) Debug.LogError("Level Button reference is missing!", this);     
    }

    private void OnEnable()
    {
        // Register button click.
        if (button != null) button.onClick.AddListener(LoadLevel);     
    }

    private void OnDisable()
    {
        // Remove listener to prevent duplicate registrations.
        if (button != null) button.onClick.RemoveListener(LoadLevel);       
    }

    private void LoadLevel()
    {
        if (sceneManager.Instance == null)
        {
            Debug.LogError("SceneManager instance is missing!", this);
            return;
        }
        sceneManager.Instance.LoadLevel(sceneName);
    }

    // Used by LevelSelectionMenuManager.
    public void SetInteractable(bool state)
    {
        if (button != null) button.interactable = state;     
    }
}
