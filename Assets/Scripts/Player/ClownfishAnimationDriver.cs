using UnityEngine;

[RequireComponent(typeof(FishInteractionDetector))]
public class ClownfishAnimationDriver : MonoBehaviour
{
    private static readonly int EatState = Animator.StringToHash("Eat");

    [SerializeField] private Animator animator;

    private FishInteractionDetector interactionDetector;

    private void Awake()
    {
        interactionDetector = GetComponent<FishInteractionDetector>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void OnEnable()
    {
        if (interactionDetector == null)
        {
            interactionDetector = GetComponent<FishInteractionDetector>();
        }

        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed += HandleFishConsumed;
        }
    }

    private void OnDisable()
    {
        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed -= HandleFishConsumed;
        }
    }

    private void HandleFishConsumed(Fish fish)
    {
        if (animator != null && animator.isActiveAndEnabled)
        {
            animator.Play(EatState, 0, 0f);
        }
    }
}
