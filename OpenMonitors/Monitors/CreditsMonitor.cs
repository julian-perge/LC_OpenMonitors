using System.Collections;
using TMPro;
using UnityEngine;
using static OpenMonitors.Plugin;

namespace OpenMonitors.Monitors;

public class CreditsMonitor : MonoBehaviour
{
    public static CreditsMonitor Instance = null!;

    private Terminal _terminal = null!;

    private TextMeshProUGUI _textMesh = null!;

    public void Start()
    {
        if (!Instance) Instance = this;
        ModLogger.LogDebug($"{name} -> Start()");
        _textMesh = GetComponent<TextMeshProUGUI>();
        _terminal = FindObjectOfType<Terminal>();
        UpdateMonitor();
    }

    public void UpdateMonitor()
    {
        ModLogger.LogDebug($"{name} -> UpdateMonitor()");
        _textMesh.text = Config.HideCredits.Value ? string.Empty : $"CREDITS:\n${_terminal.groupCredits}";
    }

    private IEnumerator yieldUpdate()
    {
        yield return Setup.WaitUntilMonitorsAreLoaded();
        UpdateMonitor();
    }
}
