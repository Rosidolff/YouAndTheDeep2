#ifndef UNDERWATER_SWAY_INCLUDED
#define UNDERWATER_SWAY_INCLUDED

// Per material sway settings (_SwayAmount, _SwaySpeed, _SwayHeight, _WindResponse) are declared
// inside UnityPerMaterial in UnderwaterSwayInput.hlsl, which must be included before this file.

// Set by UnderwaterWind.cs from the scene Wind Zone: xy = direction on the XZ plane, z = strength, w = turbulence.
// Without a Wind Zone it is zero and plants keep a gentle idle sway along +X.
float4 _UnderwaterWind;

float3 UnderwaterSway(float3 positionOS)
{
    // Only the upper part bends: zero at the pivot (base), full at _SwayHeight
    float height = saturate(positionOS.y / max(_SwayHeight, 0.01));
    float bend = height * height;

    float3 pivotWS = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23);
    float objectScale = length(float3(UNITY_MATRIX_M._m01, UNITY_MATRIX_M._m11, UNITY_MATRIX_M._m21));

    float2 direction = _UnderwaterWind.xy;
    direction = dot(direction, direction) > 0.0001 ? normalize(direction) : float2(1.0, 0.25);
    float strength = _UnderwaterWind.z * _WindResponse;
    float turbulence = _UnderwaterWind.w * _WindResponse;

    // Each plant gets its own phase from its position, so they do not move in sync
    float phase = _Time.y * _SwaySpeed * (1.0 + strength * 0.5) + dot(pivotWS.xz, float2(0.37, 0.23));
    float wave = sin(phase) + 0.35 * (1.0 + turbulence) * sin(phase * 2.7 + 1.3);
    float amount = _SwayAmount * objectScale * (1.0 + strength * 1.5);

    float3 alongWS = float3(direction.x, 0.0, direction.y);
    float3 acrossWS = float3(-direction.y, 0.0, direction.x);
    float3 offsetWS = alongWS * (wave * amount + strength * _SwayAmount * objectScale * 0.6)
                    + acrossWS * sin(phase * 1.3 + 0.7) * amount * 0.3;
    offsetWS *= bend;

    return positionOS + mul((float3x3)UNITY_MATRIX_I_M, offsetWS);
}

// Wraps a URP vertex function so the vertex is swayed before the original pass runs.
// positionField is the name of the object space position in that pass (positionOS, or position in DepthOnly).
#define UW_SWAY_VERTEX(name, original, positionField) \
    Varyings name(Attributes input) \
    { \
        UNITY_SETUP_INSTANCE_ID(input); \
        input.positionField.xyz = UnderwaterSway(input.positionField.xyz); \
        return original(input); \
    }

#endif
