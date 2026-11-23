using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shows one battery icon per battery of the submarine, the health as hexagons and the torpedoes left.
/// The battery on the right is the one in use: it empties with its glow and shows the low light
/// warning, and new batteries simply appear.
/// </summary>
public class HUDManager : MonoBehaviour
{
    [Header("Batteries")]
    [SerializeField] private Transform batteryRow; // Horizontal layout with the battery icons
    [SerializeField] private GameObject batteryTemplate; // First icon; the others are copies of it
    [SerializeField] private GameObject lowBatteryWarning;
    [SerializeField] private Color batteryColor = new Color(0.55f, 0.9f, 0.95f);
    [SerializeField] private Color lowBatteryColor = new Color(1f, 0.6f, 0.2f);

    [Header("Health")]
    [SerializeField] private Image[] healthIcons;
    [SerializeField] private Sprite fullHealthSprite;
    [SerializeField] private Sprite emptyHealthSprite;

    [Header("Torpedoes")]
    [SerializeField] private TextMeshProUGUI ammoText;

    PlayerHealth playerHealth;
    PlayerShooting playerShooting;
    PlayerBattery playerBattery;
    List<GameObject> batteryIcons = new List<GameObject>();

    void Start()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        playerShooting = FindAnyObjectByType<PlayerShooting>();
        playerBattery = FindAnyObjectByType<PlayerBattery>();
        batteryIcons.Add(batteryTemplate);
    }

    void Update()
    {
        ShowBatteries();
        ShowHealth();
        ammoText.text = "x " + playerShooting.CurrentAmmo;
    }

    /// <summary>
    /// Keeps one icon per battery: the last one is the battery in use, the others are full.
    /// </summary>
    private void ShowBatteries()
    {
        int count = Mathf.Max(1, playerBattery.BatteryCount);

        // Add copies of the first icon when the submarine picks up more batteries
        while (batteryIcons.Count < count)
        {
            batteryIcons.Add(Instantiate(batteryTemplate, batteryRow));
        }

        bool low = playerBattery.IsLow;
        float currentCharge = playerBattery.IsEmpty ? 0f : playerBattery.CurrentBatterySeconds / playerBattery.SecondsPerBattery;

        for (int i = 0; i < batteryIcons.Count; i++)
        {
            bool inUse = i == count - 1;
            batteryIcons[i].SetActive(i < count);
            SetBatteryIcon(batteryIcons[i], inUse ? currentCharge : 1f, inUse && low ? lowBatteryColor : batteryColor);
        }

        lowBatteryWarning.SetActive(low);
    }

    /// <summary>
    /// Fills a battery icon and its glow up to the given charge, from the bottom.
    /// </summary>
    private void SetBatteryIcon(GameObject icon, float charge, Color color)
    {
        Image fill = icon.transform.Find("Fill").GetComponent<Image>();
        Image glow = icon.transform.Find("Glow").GetComponent<Image>();

        fill.fillAmount = charge;
        fill.color = color;
        glow.fillAmount = charge;
        glow.color = new Color(color.r, color.g, color.b, 0.55f);
    }

    private void ShowHealth()
    {
        for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].sprite = i < playerHealth.CurrentHealth ? fullHealthSprite : emptyHealthSprite;
        }
    }
}
