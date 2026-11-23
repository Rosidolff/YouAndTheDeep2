using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Material inspector of the UnderwaterSway shader: the normal URP Lit inspector plus the sway settings.
/// URP's LitShader inspector is internal, so it is created by name and every call is passed to it.
/// </summary>
public class UnderwaterSwayShaderGUI : ShaderGUI
{
    private ShaderGUI litGUI;

    private ShaderGUI LitGUI
    {
        get
        {
            if (litGUI == null)
            {
                Type litType = Type.GetType("UnityEditor.Rendering.Universal.ShaderGUI.LitShader, Unity.RenderPipelines.Universal.Editor");
                if (litType != null) litGUI = (ShaderGUI)Activator.CreateInstance(litType, true);
            }
            return litGUI;
        }
    }

    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        if (LitGUI != null) LitGUI.OnGUI(materialEditor, properties);
        else base.OnGUI(materialEditor, properties);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Underwater Sway", EditorStyles.boldLabel);
        materialEditor.ShaderProperty(FindProperty("_SwayAmount", properties), "Sway Amount (m)");
        materialEditor.ShaderProperty(FindProperty("_SwaySpeed", properties), "Sway Speed");
        materialEditor.ShaderProperty(FindProperty("_SwayHeight", properties), "Sway Height (m)");
        materialEditor.ShaderProperty(FindProperty("_WindResponse", properties), "Wind Zone Response");
    }

    public override void AssignNewShaderToMaterial(Material material, Shader oldShader, Shader newShader)
    {
        if (LitGUI != null) LitGUI.AssignNewShaderToMaterial(material, oldShader, newShader);
        else base.AssignNewShaderToMaterial(material, oldShader, newShader);
    }

    public override void ValidateMaterial(Material material)
    {
        if (LitGUI != null) LitGUI.ValidateMaterial(material);
    }
}
