using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerParry playerParry;


    private void Update()
    {
        float speed = playerMovement.GetCurrentVelocity().magnitude;
        animator.SetBool("isMoving", speed > 0.1f);

        if (playerParry.GetSuccessfulParry())
        {
            animator.SetTrigger("TriggerSlash");
            playerParry.SetSuccessfulParry(false);
        }

        if(playerMovement.GetHitBoundingWall())
        {
            animator.SetTrigger("TriggerWallHit");
            playerMovement.SetHitBoundingWall(false);
        }
    }
}


