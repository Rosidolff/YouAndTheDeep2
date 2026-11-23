using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Animates the sea creatures by code, because their models have bones but no animation clips.
/// Each bone is recognised by its name, so adding the component to the prefab is enough.
/// </summary>
public class CreatureAnimator : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1f;
    [SerializeField] private float amplitudeMultiplier = 0.8f;
    [SerializeField, Range(0f, 0.3f)] private float breathScale = 0f; // Whole body breathing, for models without bones
    [SerializeField] private float breathSpeed = 1.2f;

    private class Joint
    {
        public Transform bone;
        public Quaternion baseRotation;
        public float amplitude;
        public float speed;
        public float phase;
    }

    List<Joint> joints = new List<Joint>();
    Vector3 baseScale;
    float randomPhase;

    void Awake()
    {
        // A random phase keeps all the creatures from moving at the same time
        randomPhase = Random.value * Mathf.PI * 2f;
        baseScale = transform.localScale;
        FindJoints();
    }

    void LateUpdate()
    {
        AnimateJoints();
        AnimateBreath();
    }

    /// <summary>
    /// Collects the bones that have a movement rule.
    /// </summary>
    private void FindJoints()
    {
        foreach (SkinnedMeshRenderer skin in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            for (int i = 0; i < skin.bones.Length; i++)
            {
                Transform bone = skin.bones[i];
                if (bone != null && GetRule(bone.name, i, out float amplitude, out float speed, out float phase))
                {
                    joints.Add(new Joint { bone = bone, baseRotation = bone.localRotation, amplitude = amplitude, speed = speed, phase = phase });
                }
            }
        }
    }

    /// <summary>
    /// Defines how each part moves, depending on the name of its bone.
    /// </summary>
    private static bool GetRule(string name, int index, out float amplitude, out float speed, out float phase)
    {
        amplitude = 0f; speed = 0f; phase = index * 0.7f;

        if (name.StartsWith("Claw")) { amplitude = 18f; speed = 2.2f; phase = name.EndsWith(".L") ? 0f : Mathf.PI; }
        else if (name.StartsWith("Leg_")) { amplitude = 14f; speed = 6f; phase = index % 2 == 0 ? 0f : Mathf.PI; }
        else if (name.StartsWith("Arm_")) { amplitude = name.EndsWith("_02") ? 20f : 11f; speed = 1.4f; }
        else if (name == "Mantle") { amplitude = 5f; speed = 3f; }
        else if (name == "MantleTip") { amplitude = 9f; speed = 3f; }
        else if (name.StartsWith("Tentacle_")) { amplitude = 14f; speed = 2f; }
        else if (name == "Spine") { amplitude = 3f; speed = 3f; }
        else if (name == "TailFin") { amplitude = 16f; speed = 3.5f; }
        else if (name == "Tail") { amplitude = 16f; speed = 5f; }
        else if (name.StartsWith("Tail_")) { amplitude = 9f; speed = 1.6f; }
        else if (name == "Neck" || name == "Head") { amplitude = 3f; speed = 1.2f; }
        else if (name.StartsWith("Body_")) { amplitude = 4f; speed = 3f; }
        else if (name == "Body") { amplitude = 7f; speed = 0.8f; }
        else if (name == "Tip") { amplitude = 11f; speed = 0.8f; }
        else if (name == "Lid") { amplitude = 8f; speed = 0.7f; }

        return amplitude > 0f;
    }

    /// <summary>
    /// Swings each bone with two out of phase waves, so the movement shows whatever the bone orientation.
    /// </summary>
    private void AnimateJoints()
    {
        float time = Time.time * speedMultiplier;

        foreach (Joint joint in joints)
        {
            float wave = joint.speed * time + joint.phase + randomPhase;
            float amount = joint.amplitude * amplitudeMultiplier;
            joint.bone.localRotation = joint.baseRotation * Quaternion.Euler(Mathf.Sin(wave) * amount, 0f, Mathf.Cos(wave * 0.8f) * amount * 0.6f);
        }
    }

    private void AnimateBreath()
    {
        if (breathScale <= 0f) return;

        transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * breathSpeed + randomPhase) * breathScale);
    }
}
