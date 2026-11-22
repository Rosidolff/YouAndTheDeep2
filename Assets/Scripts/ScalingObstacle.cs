using UnityEngine;
using DG.Tweening;

/// <summary>
/// Obstacle that grows and shrinks forever. With onlyVertical it only stretches upwards, so the base
/// stays on the floor when the pivot of the model is at its base.
/// </summary>
public class ScalingObstacle : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.8f;
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private float delay = 0f;
    [SerializeField] private bool onlyVertical = false; // Stretch only on the Y axis

    void Start()
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = onlyVertical
            ? new Vector3(startScale.x, startScale.y * scaleMultiplier, startScale.z)
            : startScale * scaleMultiplier;

        // Grow and shrink from the original scale forever
        transform.DOScale(targetScale, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
