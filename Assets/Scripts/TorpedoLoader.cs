using UnityEngine;

/// <summary>
/// Shows the loaded torpedo in the submarine tubes: it hides when a torpedo is fired and slides
/// back out when the next one is ready. With no ammo the tubes stay empty.
/// </summary>
public class TorpedoLoader : MonoBehaviour
{
    [SerializeField] private float retractDistance = 0.7f;
    [SerializeField] private float reloadTime = 0.3f;

    PlayerShooting playerShooting;
    Transform[] tubeTorpedoes;
    Vector3[] restPositions;
    float loadProgress = 1f;

    void Start()
    {
        playerShooting = GetComponent<PlayerShooting>();
        FindTubeTorpedoes();
    }

    void Update()
    {
        bool ready = playerShooting.IsTorpedoLoaded;
        loadProgress = ready ? Mathf.MoveTowards(loadProgress, 1f, Time.deltaTime / reloadTime) : 0f;

        float eased = Mathf.SmoothStep(0f, 1f, loadProgress);
        for (int i = 0; i < tubeTorpedoes.Length; i++)
        {
            tubeTorpedoes[i].gameObject.SetActive(ready);
            tubeTorpedoes[i].localPosition = restPositions[i] + Vector3.back * ((1f - eased) * retractDistance);
        }
    }

    /// <summary>
    /// Finds the torpedoes inside the tubes of the active submarine model.
    /// </summary>
    private void FindTubeTorpedoes()
    {
        var found = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in GetComponentsInChildren<Transform>())
        {
            if (child.name.StartsWith("TubeTorpedo")) found.Add(child);
        }

        tubeTorpedoes = found.ToArray();
        restPositions = new Vector3[tubeTorpedoes.Length];
        for (int i = 0; i < tubeTorpedoes.Length; i++) restPositions[i] = tubeTorpedoes[i].localPosition;
    }
}
