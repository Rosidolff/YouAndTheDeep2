using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Short flash of an underwater explosion: the light fades out quickly and only the particles remain.
/// It also shakes the camera from the place of the explosion (the impulse fades with the distance).
/// </summary>
public class ExplosionFlash : MonoBehaviour
{
    [SerializeField] private Light flash;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float shakeForce = 0.6f;

    void Start()
    {
        flash.DOIntensity(0f, duration).SetEase(Ease.OutQuad);
        GetComponent<CinemachineImpulseSource>().GenerateImpulseWithForce(shakeForce);
    }

    void OnDestroy()
    {
        flash.DOKill();
    }
}
