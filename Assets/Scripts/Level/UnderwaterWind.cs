using UnityEngine;

/// <summary>
/// Sends this Wind Zone to the UnderwaterSway shader, so corals and seaweed sway harder with Main and
/// shake more with Turbulence. The current flows along the blue arrow (forward) of the object.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(WindZone))]
public class UnderwaterWind : MonoBehaviour
{
    private static readonly int windId = Shader.PropertyToID("_UnderwaterWind");

    private WindZone windZone;

    void OnEnable()
    {
        windZone = GetComponent<WindZone>();
    }

    void Update()
    {
        // Direction of the current on the floor plane
        Vector2 direction = new Vector2(transform.forward.x, transform.forward.z);
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.right;
        direction.Normalize();

        // Pulse makes the current come in waves, like the Wind Zone does with trees
        float pulse = 1f + Mathf.Sin(Time.time * windZone.windPulseFrequency * 2f * Mathf.PI) * windZone.windPulseMagnitude;

        Shader.SetGlobalVector(windId, new Vector4(direction.x, direction.y, windZone.windMain * pulse, windZone.windTurbulence));
    }

    void OnDisable()
    {
        Shader.SetGlobalVector(windId, Vector4.zero);
    }
}
