using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Makes a menu button grow a little and play a sound when the mouse goes over it, and play another
/// sound when it is pressed (on press, not on release, so it is heard before the button loads another scene).
/// It can also spin a 3D preview object, show a highlight and swap a renderer to lit (emissive) materials while the mouse is over it. The sounds play on the AudioSource
/// of the canvas (routed to the SFX mixer group).
/// </summary>
public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float hoverScale = 1.1f;

    [Header("Optional 3D preview")]
    [SerializeField] private Transform previewObject; // Spins while the mouse is over the button
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private GameObject hoverHighlight; // Shown only while the mouse is over the button (a light, a glow...)
    [SerializeField] private Renderer litRenderer; // Its materials change to litMaterials while the mouse is over the button
    [SerializeField] private Material[] litMaterials;

    AudioSource audioSource;
    Button button;
    bool isHovered;
    Material[] normalMaterials;

    void Awake()
    {
        audioSource = GetComponentInParent<AudioSource>();
        button = GetComponent<Button>();
        if (litRenderer != null) normalMaterials = litRenderer.sharedMaterials;
    }

    void Update()
    {
        if (isHovered && previewObject != null)
        {
            // Unscaled time, so it also spins in the pause menu
            previewObject.Rotate(Vector3.up, spinSpeed * Time.unscaledDeltaTime, Space.World);
        }
    }

    void OnDisable()
    {
        // A panel can close while the mouse is over the button: go back to normal
        SetHovered(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;

        SetHovered(true);
        audioSource.PlayOneShot(hoverSound);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHovered(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        audioSource.PlayOneShot(clickSound);
    }

    private void SetHovered(bool hovered)
    {
        isHovered = hovered;
        transform.localScale = hovered ? Vector3.one * hoverScale : Vector3.one;
        if (hoverHighlight != null) hoverHighlight.SetActive(hovered);
        if (litRenderer != null && normalMaterials != null) litRenderer.sharedMaterials = hovered ? litMaterials : normalMaterials;
    }
}
