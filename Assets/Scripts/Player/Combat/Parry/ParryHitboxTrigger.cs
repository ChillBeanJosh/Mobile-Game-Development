using System.Collections.Generic;
using UnityEngine;

public class ParryHitboxTrigger : MonoBehaviour
{
    [Header("References: ")]
    [SerializeField] private PlayerParry playerParry;
    [SerializeField] private PlayerMovement playerMovement;
    [Space]
    [SerializeField] private ParticleSystem parrySuccessEffect;
    [SerializeField] private ParticleSystem parrySuccessEffect2;
    [SerializeField] private AudioSource audioSource;
    [Space]

    [Header("Parry Success Effects:")]
    [SerializeField] private float parryDurationExtension = 0.5f;
    [SerializeField] private float movementIncreaseFactor = 0.1f;

    private readonly HashSet<Collider> _nearbyParryables = new HashSet<Collider>();
    private readonly HashSet<Transform> _parriedTargetsThisWindow = new HashSet<Transform>();

    private void OnTriggerEnter(Collider other)
    {
        //Ensure the collider is tagged as "Parryable" before proceeding:
        if (!other.CompareTag("Parryable")) return;


        if (_nearbyParryables.Add(other)) UpdateNearbyState();
        TryParry(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (_nearbyParryables.Remove(other)) UpdateNearbyState();
    }


    private void Update()
    {
        int previousCount = _nearbyParryables.Count;

        _nearbyParryables.RemoveWhere(target => target == null);
        if (previousCount != _nearbyParryables.Count) UpdateNearbyState();
    }

    private void UpdateNearbyState()
    {
        _nearbyParryables.RemoveWhere(target => target == null);
        if (playerParry != null) playerParry.SetParryableNearby(_nearbyParryables.Count > 0);     
    }

    public void BeginParryWindow()
    {
        _parriedTargetsThisWindow.Clear();

        _nearbyParryables.RemoveWhere(target => target == null);
        foreach (Collider target in _nearbyParryables) TryParry(target);
    }

    private void TryParry(Collider other)
    {
        if (playerParry == null || playerMovement == null || other == null || !playerParry.IsParrying()) return;

        Transform targetIdentity = other.attachedRigidbody != null
            ? other.attachedRigidbody.transform
            : other.transform.root;

        if (!_parriedTargetsThisWindow.Add(targetIdentity)) return;

        Debug.Log($"[Parry Success!] Deflected or countered: {other.gameObject.name}");
        PlayParticleEffect();
        IncreaseSpeed();
        playerParry.SetSuccessfulParry(true);
        playerParry.ExtendParryDuration(parryDurationExtension + StatusUpgrade.Instance.GetUpgradedParryDuration());
    }

    private void PlayParticleEffect()
    {
        if (parrySuccessEffect != null)
        {
            parrySuccessEffect.Play();
        }

        if (parrySuccessEffect2 != null)
        {
            parrySuccessEffect2.Play();
        }

        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    private void IncreaseSpeed()
    {
        Vector3 currentVel = playerMovement.GetCurrentVelocity();
        Vector3 velocityGain = currentVel * (1f + (movementIncreaseFactor + StatusUpgrade.Instance.GetUpgradedParrySpeedIncreaseFactor()));
        playerMovement.AddImpulse(velocityGain);
    }

    private void OnDisable()
    {
        _nearbyParryables.Clear();
        _parriedTargetsThisWindow.Clear();

        if (playerParry != null) playerParry.SetParryableNearby(false);      
    }
}
