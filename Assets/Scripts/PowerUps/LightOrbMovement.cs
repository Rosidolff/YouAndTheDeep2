using DG.Tweening;
using UnityEngine;

/// <summary>
/// Makes a battery light orb float up and down and pulse its light, so it reads as something alive
/// and can be seen even in total darkness.
/// </summary>
public class LightOrbMovement : MonoBehaviour
{
    [Header("Float Settings")]
    [SerializeField] private float floatHeight = 0.25f;
    [SerializeField] private float floatDuration = 2.8f;

    [Header("Pulse Settings")]
    [SerializeField] private Light orbLight;
    [SerializeField] private Transform halo;
    [SerializeField] private float pulseAmount = 0.3f;
    [SerializeField] private float pulseDuration = 1.6f;

    void Start()
    {
        float delay = Random.Range(0f, floatDuration); // Keeps the orbs from moving at the same time

        transform.DOLocalMoveY(transform.localPosition.y + floatHeight, floatDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay);

        orbLight.DOIntensity(orbLight.intensity * (1f + pulseAmount), pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay);

        halo.DOScale(halo.localScale * (1f + pulseAmount), pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay);
    }

    void OnDestroy()
    {
        transform.DOKill();
        orbLight.DOKill();
        halo.DOKill();
    }
}
