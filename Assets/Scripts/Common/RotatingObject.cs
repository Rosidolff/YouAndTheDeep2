using UnityEngine;
using DG.Tweening;

/// <summary>
/// Spins forever around the given axis. Generic: used by obstacles, enemies and power ups.
/// </summary>
public class RotatingObject : MonoBehaviour
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private Vector3 rotationDirection = new Vector3(0, 0, 90);

    void Start()
    {
        transform.DOLocalRotate(rotationDirection, duration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}