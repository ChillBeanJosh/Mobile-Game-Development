using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusIndicators : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] private PlayerParry playerParry;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform targetCamera;

    [Space]

    [Header("UI Icons:")]
    [SerializeField] private Image eyeIcon;
    [SerializeField] private Image swordIcon;
    [SerializeField] private Image shieldIcon;

    private void Awake()
    {
        // Hide all indicators when the game starts.
        SetIcon(eyeIcon, false);
        SetIcon(swordIcon, false);
        SetIcon(shieldIcon, false);
    }

    private void Update()
    {
        if (playerParry == null || playerMovement == null)
        {
            return;
        }

        bool isParrying = playerParry.IsParrying();

        // EYE:
        // An enemy is nearby and the player is not parrying.
        bool showEye =
            playerParry.HasParryableNearby() && !isParrying;

        // SWORD:
        // The player is currently parrying.
        bool showSword = isParrying;

        // SHIELD:
        // ShadowStrike protection is available.
        bool showShield = playerMovement.GetShadowStrike();

        SetIcon(eyeIcon, showEye);
        SetIcon(swordIcon, showSword);
        SetIcon(shieldIcon, showShield);
    }

    private void SetIcon(Image icon, bool visible)
    {
        if (icon != null && icon.enabled != visible)
        {
            icon.enabled = visible;
        }
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            if (Camera.main != null)
            {
                targetCamera = Camera.main.transform;
            }
            else
            {
                return;
            }
        }

        // Camera-aligned billboard: stays upright relative to the camera's view
        transform.rotation = targetCamera.rotation;
    }
}
