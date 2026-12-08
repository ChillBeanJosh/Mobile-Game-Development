using UnityEngine;

public class HurtboxTrigger : MonoBehaviour
{
    [Header("References: ")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private ParticleSystem playerHurtEffect;
    [SerializeField] private ParticleSystem shadowSneakEffect;
    [SerializeField] private AudioSource audioSource;
    [Space]

    [Header("Hurtbox Effects:")]
    [SerializeField] private float movementReductionFactor = 0.5f; 

    private void OnTriggerEnter(Collider other)
    { 
        if (other.CompareTag("Parryable"))
        {
            Debug.Log($"[Hurtbox Triggered] Player hit by: {other.gameObject.name}");

            if (playerMovement.GetShadowStrike() == true)
            {
                //If ShadowStrike Is True -> Automatically Parry Instead Of Hurt:
                shadowSneakEffect.Play();
                IncreaseSpeed();
                playerMovement.SetShadowStrike(false);
            }
            else
            {
                PlayParticleEffect(); 
                ReduceSpeed();
            }
        }
    }

    private void PlayParticleEffect()
    {
       if(playerHurtEffect != null)
       { 
           playerHurtEffect.Play();
       }

        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
    
    private void IncreaseSpeed()
    {
        Vector3 currentVel = playerMovement.GetCurrentVelocity();
        Vector3 velocityGain = currentVel * 2;
        playerMovement.AddImpulse(velocityGain);
        Debug.Log("PLAYER HAS GOTTEN SHADOW STRIKE BOOST!!!!");
    }

    private void ReduceSpeed()
    {
        Vector3 currentVel = playerMovement.GetCurrentVelocity();
        Vector3 velocityLoss = -currentVel * (1 - (movementReductionFactor + StatusUpgrade.Instance.GetUpgradedParrySpeedDecreaseFactor()));
        playerMovement.AddImpulse(velocityLoss);
    }
}
