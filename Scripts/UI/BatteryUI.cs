using RocketSmash;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BatteryUI : MonoBehaviour
{
    public static BatteryUI Instance;

    [Header("UI References")]
    public GameObject endScreenPanel;           // Drag EndScreenPanel here
    public TextMeshProUGUI targetsText;         // "Targets Destroyed: X"
    public TextMeshProUGUI energyText;          // "Energy: +X J / -X J"
    public TextMeshProUGUI potentialDiffText;   // "Potential Difference: X V"
    public Image batteryFill;                   // Image set to Filled -> Horizontal

    [Header("Animation Settings")]
    public float chargeSpeed = 1.5f;            // Speed of fill animation

    [Header("Battery Settings")]
    public int maxEnergy = 200;                 // Maximum positive energy for full battery

    // Internal state
    public int totalEnergy = 0;                 // ✅ Made public for WinUI access
    private Coroutine fillCoroutine = null;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }

    void Start()
    {
        if (endScreenPanel != null)
            endScreenPanel.SetActive(false); // Ensure hidden at start

        // Initialize UI immediately
        UpdateUIImmediate();
    }

    // Called every time a non-final wall is hit
    public void UpdateEnergy(int energyDelta)
    {
        totalEnergy += energyDelta;
        UpdateUIAnimated();
        Debug.Log($"BatteryUI: energy delta {energyDelta}, totalEnergy {totalEnergy}");
    }

    // Called by BlockWall on final hit to force a final value
    public void UpdateBattery(int currentEnergy, int maxEnergyParam, int targetsDestroyed)
    {
        totalEnergy = currentEnergy;
        maxEnergy = Mathf.Max(1, maxEnergyParam);
        UpdateUIAnimated();
    }

    // Show final summary panel (can be called after UpdateBattery)
    public void ShowFinalBattery()
    {
        if (endScreenPanel != null)
            endScreenPanel.SetActive(true);
    }

    // Instant update (no animation)
    private void UpdateUIImmediate()
    {
        int destroyedTargets = (Player.m_Main != null) ? Player.m_Main.m_Score : 0;
        if (targetsText != null) targetsText.text = $"Targets Destroyed: {destroyedTargets}";

        if (energyText != null) energyText.text = $"Energy: {totalEnergy} J";

        float potential = CalculatePotentialDifference(totalEnergy, destroyedTargets);
        if (potentialDiffText != null) potentialDiffText.text = $"Potential Difference: {potential:F1} V";

        if (batteryFill != null)
            batteryFill.fillAmount = Mathf.Clamp01((float)totalEnergy / maxEnergy);
    }

    // Animated UI update
    private void UpdateUIAnimated()
    {
        int destroyedTargets = (Player.m_Main != null) ? Player.m_Main.m_Score : 0;
        if (targetsText != null) targetsText.text = $"Targets Destroyed: {destroyedTargets}";

        if (energyText != null) energyText.text = $"Energy: {totalEnergy} J";

        float potential = CalculatePotentialDifference(totalEnergy, destroyedTargets);
        if (potentialDiffText != null) potentialDiffText.text = $"Potential Difference: {potential:F1} V";

        float targetFill = Mathf.Clamp01((float)totalEnergy / maxEnergy);
        if (fillCoroutine != null) StopCoroutine(fillCoroutine);
        fillCoroutine = StartCoroutine(AnimateFill(targetFill));
    }

    private IEnumerator AnimateFill(float targetFill)
    {
        if (batteryFill == null)
            yield break;

        float startFill = batteryFill.fillAmount;
        float elapsed = 0f;
        float duration = Mathf.Clamp(1f / Mathf.Max(0.001f, chargeSpeed), 0.1f, 3f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            batteryFill.fillAmount = Mathf.Lerp(startFill, targetFill, t);
            yield return null;
        }

        batteryFill.fillAmount = targetFill;
        fillCoroutine = null;
    }

    private float CalculatePotentialDifference(int E, int destroyedTargets)
    {
        if (destroyedTargets <= 0) return 0f;
        return (float)E / destroyedTargets; // Simplified V = E / Q
    }

    // ✅ Fully implemented to avoid NotImplementedException
    public int GetCurrentEnergy()
    {
        return totalEnergy;
    }
}
