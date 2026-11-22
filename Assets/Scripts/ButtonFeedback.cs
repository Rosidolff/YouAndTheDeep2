using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Makes a menu button grow a little and play a sound when the mouse goes over it, and play another
/// sound when it is pressed (on press, not on release, so it is heard before the button loads another scene). The sounds play on the AudioSource of the canvas (routed to the SFX mixer group).
/// </summary>
public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float hoverScale = 1.1f;

    AudioSource audioSource;
    Button button;

    void Awake()
    {
        audioSource = GetComponentInParent<AudioSource>();
        button = GetComponent<Button>();
    }

    void OnDisable()
    {
        // A panel can close while the mouse is over the button: go back to the normal size
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;

        transform.localScale = Vector3.one * hoverScale;
        audioSource.PlayOneShot(hoverSound);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = Vector3.one;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        audioSource.PlayOneShot(clickSound);
    }
}
