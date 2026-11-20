using DG.Tweening;
using UnityEngine;

/// <summary>
/// Makes a puffer fish or a sea urchin inflate and deflate forever, with a pause while deflated,
/// so the player can read the rhythm and pass when it is small.
/// </summary>
public class EnemyInflate : MonoBehaviour
{
    [SerializeField] private float inflatedScale = 1.8f; // Size when inflated, compared to its normal size
    [SerializeField] private float inflateDuration = 0.6f;
    [SerializeField] private float holdTime = 1.2f; // Time it stays inflated
    [SerializeField] private float restTime = 1.5f; // Time it stays deflated
    [SerializeField] private float startDelay = 0f;

    void Start()
    {
        Vector3 normalScale = transform.localScale;

        DOTween.Sequence()
            .AppendInterval(restTime)
            .Append(transform.DOScale(normalScale * inflatedScale, inflateDuration).SetEase(Ease.OutBack))
            .AppendInterval(holdTime)
            .Append(transform.DOScale(normalScale, inflateDuration).SetEase(Ease.InOutSine))
            .SetLoops(-1)
            .SetDelay(startDelay)
            .SetTarget(transform);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
