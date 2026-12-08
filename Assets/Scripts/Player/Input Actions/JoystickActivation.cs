using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

public class JoystickActivation : MonoBehaviour
{
    [Header("References: ")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private OnScreenStick JoystickControl;
    [SerializeField] private OnScreenButton Impulse;
    [SerializeField] private Image JoystickImage;


    public void Update()
    {
        if (playerMovement == null) return;
        float currentSpeed = playerMovement.GetCurrentVelocity().magnitude;
        bool isMovementActive = playerMovement.IsMovementActive();

        bool playerIsMoving = currentSpeed > 0f;

        bool showJoystick = isMovementActive || !playerIsMoving;
        bool showImpulse = !playerIsMoving && !isMovementActive;


        if (JoystickControl != null && JoystickControl.gameObject.activeSelf != showJoystick) JoystickControl.gameObject.SetActive(showJoystick);
        if (JoystickImage != null) JoystickImage.enabled = showJoystick;


        if (Impulse != null && Impulse.gameObject.activeSelf != showImpulse) Impulse.gameObject.SetActive(showImpulse);
    }
}