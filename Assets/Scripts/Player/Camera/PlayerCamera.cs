using UnityEngine;

public struct CameraInput
{
    public Vector2 Look;
}

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.1f;
    private const string SensitivityKey = "PlayerSensitivity";
    private Vector3 _eulerAngles;

    public void Initialize(Transform target)
    {
        // Load saved sensitivity
        sensitivity = PlayerPrefs.GetFloat(
            SensitivityKey,
            sensitivity
        );


        transform.position = target.position;
        transform.eulerAngles = _eulerAngles = target.eulerAngles;
    }

    public void UpdatePosition(Transform target)
    {
        transform.position = target.position;
    }

    public void SetRotation(Vector3 targetRotation)
    {
        transform.rotation = Quaternion.Euler(targetRotation);
    }

    public void UpdateRotation(CameraInput input)
    {
        _eulerAngles.x += -input.Look.y * sensitivity;
        _eulerAngles.y += input.Look.x * sensitivity;

        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -89f, 89f);
        transform.eulerAngles = _eulerAngles;
    }
}