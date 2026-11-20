using DG.Tweening;
using UnityEngine;

/// <summary>
/// Short flash of an underwater explosion: the light fades out quickly and only the particles remain.
/// </summary>
public class ExplosionFlash : MonoBehaviour
{
    [SerializeField] private Light flash;
    [SerializeField] private float duration = 0.35f;

    void Start()
    {
        flash.DOIntensity(0f, duration).SetEase(Ease.OutQuad);
    }

    void OnDestroy()
    {
        flash.DOKill();
    }
}
