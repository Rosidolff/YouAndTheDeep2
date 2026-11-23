using UnityEngine;
using DG.Tweening;

/// <summary>
/// Obstacle that grows and shrinks forever. With onlyVertical it only stretches upwards, so the base
/// stays on the floor when the pivot of the model is at its base. holdTime and restTime add a pause
/// while grown and while small, so the player can read the rhythm (puffer fish and sea urchins).
/// </summary>
public class ScalingObstacle : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.8f;
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private float delay = 0f;

    [Header("Rhythm Settings")]
    [SerializeField] private float holdTime = 0f; // Time it stays grown
    [SerializeField] private float restTime = 0f; // Time it stays small
    [SerializeField] private Ease growEase = Ease.InOutSine; // OutBack makes it pop like a puffer fish
    [SerializeField] private bool onlyVertical = false; // Stretch only on the Y axis

    void Start()
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = onlyVertical
            ? new Vector3(startScale.x, startScale.y * scaleMultiplier, startScale.z)
            : startScale * scaleMultiplier;

        // Grow, wait, shrink and wait again, forever
        DOTween.Sequence()
            .AppendInterval(restTime)
            .Append(transform.DOScale(targetScale, duration).SetEase(growEase))
            .AppendInterval(holdTime)
            .Append(transform.DOScale(startScale, duration).SetEase(Ease.InOutSine))
            .SetLoops(-1)
            .SetDelay(delay)
            .SetTarget(transform);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
